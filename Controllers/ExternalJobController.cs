using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using TMSBilling.Data;
using TMSBilling.Models;

namespace TMSBilling.Controllers;

[ApiController]
[Route("api/external/jobs")]
public sealed class ExternalJobController : ControllerBase
{
    private const string ApiUser = "ExternalAPI";
    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;

    public ExternalJobController(AppDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ExternalJobRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_configuration["ExternalJobApi:ApiKey"]))
            return StatusCode(503, new { success = false, message = "External Job API key is not configured." });
        if (!IsAuthorized())
            return Unauthorized(new { success = false, message = "Invalid API key." });

        if (request?.Job == null || request.Orders == null || request.Orders.Count == 0)
            return BadRequest(new { success = false, message = "Job and at least one order are required." });
        if (request.Orders.Any(o => string.IsNullOrWhiteSpace(o.InvoiceNo)) ||
            request.Orders.Select(o => o.InvoiceNo!.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != request.Orders.Count)
            return BadRequest(new { success = false, message = "Invoice numbers are required and must be unique in the request." });
        if (request.Orders.Any(o => o.Items == null || o.Items.Count == 0))
            return BadRequest(new { success = false, message = "Every order must contain at least one item." });

        var job = request.Job;
        if (job.DeliveryDate <= job.PickupDate)
            return BadRequest(new { success = false, message = "DeliveryDate must be later than PickupDate." });
        if (request.Orders.Any(o => o.DropSequence < 1) ||
            request.Orders.Select(o => o.DropSequence).Distinct().Count() != request.Orders.Count)
            return BadRequest(new { success = false, message = "DropSequence values must be unique positive numbers." });

        var customerGroup = await _db.CustomerGroups.SingleOrDefaultAsync(x => x.SUB_CODE == job.CustomerGroup, ct);
        if (customerGroup == null)
            return BadRequest(new { success = false, message = $"Customer group '{job.CustomerGroup}' was not found." });

        if (!await _db.Warehouses.AnyAsync(x => x.wh_code == request.Orders[0].WarehouseCode, ct))
            return BadRequest(new { success = false, message = $"Warehouse '{request.Orders[0].WarehouseCode}' was not found." });
        if (!await _db.Origins.AnyAsync(x => x.origin_code == job.Origin, ct))
            return BadRequest(new { success = false, message = $"Origin '{job.Origin}' was not found." });
        if (!await _db.Destinations.AnyAsync(x => x.destination_code == job.Destination, ct))
            return BadRequest(new { success = false, message = $"Destination '{job.Destination}' was not found." });

        if (job.StartingPoint.HasValue)
        {
            var geofence = await _db.Geofences.SingleOrDefaultAsync(x => x.Id == job.StartingPoint.Value, ct);
            if (geofence == null)
                return BadRequest(new { success = false, message = "StartingPoint geofence was not found." });
            job.StartingPoint = geofence.GeofenceId;
        }

        var costRate = await _db.PriceBuys.FirstOrDefaultAsync(x =>
            x.sup_code == job.VendorPlan && x.origin == job.Origin && x.dest == job.Destination &&
            x.serv_moda == job.ServiceModa && x.truck_size == job.TruckSize, ct);
        if (costRate == null)
        {
            var vendorRates = await _db.PriceBuys
                .AsNoTracking()
                .Where(x => x.sup_code == job.VendorPlan)
                .Select(x => new
                {
                    x.id_seq,
                    origin = x.origin,
                    destination = x.dest,
                    serviceModa = x.serv_moda,
                    truckSize = x.truck_size
                })
                .Distinct()
                .ToListAsync(ct);

            var nearestRates = vendorRates
                .Select(rate =>
                {
                    var mismatchedFields = new List<string>();
                    if (!string.Equals(rate.origin?.Trim(), job.Origin?.Trim(), StringComparison.OrdinalIgnoreCase))
                        mismatchedFields.Add("origin");
                    if (!string.Equals(rate.destination?.Trim(), job.Destination?.Trim(), StringComparison.OrdinalIgnoreCase))
                        mismatchedFields.Add("destination");
                    if (!string.Equals(rate.serviceModa?.Trim(), job.ServiceModa?.Trim(), StringComparison.OrdinalIgnoreCase))
                        mismatchedFields.Add("serviceModa");
                    if (!string.Equals(rate.truckSize?.Trim(), job.TruckSize?.Trim(), StringComparison.OrdinalIgnoreCase))
                        mismatchedFields.Add("truckSize");
                    return new { rate, mismatchedFields };
                })
                .OrderBy(x => x.mismatchedFields.Count)
                .ThenBy(x => x.rate.id_seq)
                .Take(5)
                .ToList();

            var closestMismatchCount = nearestRates.FirstOrDefault()?.mismatchedFields.Count;
            var possibleMismatchedFields = vendorRates.Count == 0
                ? new[] { "vendorPlan" }
                : nearestRates
                    .Where(x => x.mismatchedFields.Count == closestMismatchCount)
                    .SelectMany(x => x.mismatchedFields)
                    .Distinct()
                    .ToArray();

            var message = vendorRates.Count == 0
                ? $"No buy rates are configured for vendor plan '{job.VendorPlan}'."
                : "No buy rate matches the requested route and vehicle settings.";

            return BadRequest(new
            {
                success = false,
                message,
                details = new
                {
                    lookupUses = new[] { "vendorPlan", "origin", "destination", "serviceModa", "truckSize" },
                    searchedCriteria = new
                    {
                        vendorPlan = job.VendorPlan,
                        origin = job.Origin,
                        destination = job.Destination,
                        serviceModa = job.ServiceModa,
                        truckSize = job.TruckSize
                    },
                    possibleMismatchedFields,
                    nearestAvailableBuyRates = nearestRates.Select(x => new
                    {
                        id = x.rate.id_seq,
                        origin = x.rate.origin,
                        destination = x.rate.destination,
                        serviceModa = x.rate.serviceModa,
                        truckSize = x.rate.truckSize,
                        mismatchedFields = x.mismatchedFields
                    })
                }
            });
        }

        var jobId = await JobController.GenerateJobIdAsync(_db, ct);
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        try
        {
            var invoices = request.Orders.Select(x => x.InvoiceNo!.Trim()).ToArray();
            if (await _db.Orders.AnyAsync(x => invoices.Contains(x.inv_no!), ct))
                return Conflict(new { success = false, message = "One or more invoice numbers already exist." });

            var orders = new List<(Order Header, ExternalJobOrder Request, PriceSell SellRate)>();
            foreach (var orderRequest in request.Orders)
            {
                var warehouse = orderRequest.WarehouseCode;
                if (string.IsNullOrWhiteSpace(warehouse) ||
                    !await _db.Warehouses.AnyAsync(x => x.wh_code == warehouse, ct))
                    return BadRequest(new { success = false, message = $"Warehouse '{warehouse}' was not found." });

                var group = await _db.CustomerGroups.SingleOrDefaultAsync(x => x.SUB_CODE == orderRequest.CustomerGroup, ct);
                var customer = group == null ? null : await _db.Customers.SingleOrDefaultAsync(x => x.CUST_CODE == group.CUST_CODE, ct);
                if (group == null || customer == null)
                    return BadRequest(new { success = false, message = $"Customer data for '{orderRequest.CustomerGroup}' was not found." });

                var sellRate = await _db.PriceSells.FirstOrDefaultAsync(x =>
                    x.cust_code == customer.MAIN_CUST && x.origin == orderRequest.Origin &&
                    x.dest == orderRequest.Destination && x.truck_size == orderRequest.TruckSize &&
                    x.serv_type == orderRequest.ServiceType && x.serv_moda == orderRequest.ServiceModa &&
                    x.charge_uom == orderRequest.ChargeUom, ct);
                if (sellRate == null)
                    return BadRequest(new { success = false, message = $"Sell rate not found for invoice {orderRequest.InvoiceNo}." });

                orders.Add((new Order
                {
                    wh_code = warehouse, sub_custid = group.SUB_CODE, cnee_code = orderRequest.ConsigneeCode,
                    inv_no = orderRequest.InvoiceNo!.Trim(), pickup_date = orderRequest.PickupDate ?? job.PickupDate,
                    delivery_date = orderRequest.DeliveryDate ?? job.DeliveryDate, origin_id = orderRequest.Origin,
                    dest_area = orderRequest.Destination, tot_pkgs = orderRequest.TotalPackages,
                    uom = orderRequest.ChargeUom, pallet_consume = orderRequest.PalletConsume,
                    pallet_delivery = orderRequest.PalletDelivery, moda_req = orderRequest.ServiceModa,
                    serv_req = orderRequest.ServiceType, truck_size = orderRequest.TruckSize,
                    remark = orderRequest.Remark, do_rcv_date = orderRequest.DoReceiveDate,
                    do_rcv_time = orderRequest.DoReceiveTime, packing_type = orderRequest.PackingType,
                    order_status = 0, mceasy_status = "Draf", mceasy_order_id = "0", mceasy_is_upload = false,
                    is_b2c = orderRequest.IsB2C ? "1" : "0", entry_user = ApiUser, entry_date = DateTime.Now
                }, orderRequest, sellRate));
            }

            _db.Orders.AddRange(orders.Select(x => x.Header));
            await _db.SaveChangesAsync(ct);

            foreach (var (order, orderRequest, sellRate) in orders)
            {
                foreach (var item in orderRequest.Items)
                {
                    _db.OrderDetails.Add(new OrderDetail
                    {
                        id_seq_order = order.id_seq, wh_code = order.wh_code, sub_custid = order.sub_custid,
                        cnee_code = order.cnee_code, inv_no = order.inv_no, delivery_date = order.delivery_date,
                        item_category = item.Category, pkg_unit = item.Unit, item_name = item.Name,
                        item_length = item.Length, item_width = item.Width, item_height = item.Height,
                        item_wgt = item.Weight, item_qty = item.Quantity, unit_qty = item.UnitQuantity,
                        pack_unit = item.Unit, koli_qty = item.PackageQuantity, full_addres = item.Address,
                        entry_user = ApiUser, entry_date = DateTime.Now
                    });

                    order.order_status = 1;
                    order.jobid = jobId;
                    order.mceasy_is_upload = false;
                }

                _db.Jobs.Add(new Job
                {
                    jobid = jobId, vendorid = costRate.sup_code, truckid = job.TruckId,
                    drivername = job.DriverName, moda_req = order.moda_req, serv_req = order.serv_req,
                    truck_size = order.truck_size, serv_moda = job.ServiceModa, charge_uom = costRate.charge_uom,
                    multidrop = (byte)(job.MultiDrop ? 1 : 0), multitrip = (byte)(job.MultiTrip ? 1 : 0),
                    job_type = job.JobType, drop_seq = orderRequest.DropSequence, ritase_seq = job.RitaseSequence,
                    inv_no = order.inv_no, origin_id = order.origin_id, dest_id = order.dest_area,
                    dvdate = order.delivery_date, pickup_date = order.pickup_date, cust_ori = order.sub_custid,
                    flag_ep = orderRequest.FlagEmptyReturn, flag_rc = orderRequest.FlagReturnCargo,
                    flag_ov = orderRequest.FlagOvernight, flag_cc = orderRequest.FlagCancellation,
                    flag_diffa = orderRequest.FlagDifferentArea,
                    flag_charge = (byte)(job.MultiDrop && orderRequest.DropSequence == 1 ? 1 : 0),
                    charge_uom_v = costRate.charge_uom, charge_uom_c = order.uom,
                    buy1 = costRate.buy1, buy2 = costRate.buy2, buy3 = costRate.buy3,
                    buy_trip2 = costRate.buytrip2, buy_trip3 = costRate.buytrip3,
                    buy_diffa = costRate.buy_diff_area, buy_ep = costRate.buy_ret_empt,
                    buy_rc = costRate.buy_ret_cargo, buy_ov = costRate.buy_ovnight, buy_cc = costRate.buy_cancel,
                    PriceBuyId = costRate.id_seq, PriceSellId = sellRate.id_seq,
                    sell1 = sellRate.sell1, sell2 = sellRate.sell2,
                    sell3 = sellRate.sell3, sell_trip2 = sellRate.selltrip2,
                    sell_trip3 = sellRate.selltrip3, sell_diffa = sellRate.sell_diff_area,
                    sell_ep = sellRate.sell_ret_empty, sell_rc = sellRate.sell_ret_cargo,
                    sell_ov = sellRate.sell_ovnight, sell_cc = sellRate.sell_cancel,
                    entry_user = ApiUser, entry_date = DateTime.Now, update_user = ApiUser, update_date = DateTime.Now
                });
            }

            _db.JobHeaders.Add(new JobHeader
            {
                jobid = jobId, cust_group = job.CustomerGroup, vendor_plan = job.VendorPlan,
                vendor_act = job.VendorActual, is_vendor = job.VendorPlan == job.VendorActual,
                pickup_date = job.PickupDate, deliv_date = job.DeliveryDate, origin = job.Origin,
                dest = job.Destination, charge_uom = job.ChargeUom, serv_moda = job.ServiceModa,
                serv_type = job.ServiceType, truck_size = job.TruckSize, truck_no = job.TruckId,
                driver_name = job.DriverName, multidrop = job.MultiDrop, multitrip = job.MultiTrip,
                ritase_seq = job.RitaseSequence, job_type = job.JobType, starting_point = job.StartingPoint,
                status_job = "DRAFT", is_integration = 0, entry_user = ApiUser, entry_date = DateTime.Now
            });

            await _db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return Ok(new { success = true, jobId, orderIds = orders.Select(x => x.Header.id_seq), invoiceNumbers = invoices });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            return StatusCode(500, new { success = false, message = "Could not create order and job.", detail = ex.GetBaseException().Message });
        }
    }

    private bool IsAuthorized()
    {
        var expected = _configuration["ExternalJobApi:ApiKey"];
        var supplied = Request.Headers["X-API-Key"].ToString();
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(supplied)) return false;
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(supplied));
    }

}

public sealed class ExternalJobRequest
{
    public ExternalJobHeader? Job { get; set; }
    public List<ExternalJobOrder> Orders { get; set; } = new();
}

public sealed class ExternalJobHeader
{
    public string CustomerGroup { get; set; } = "";
    public string VendorPlan { get; set; } = "";
    public string VendorActual { get; set; } = "";
    public DateTime PickupDate { get; set; }
    public DateTime DeliveryDate { get; set; }
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public string TruckSize { get; set; } = "";
    public string ServiceModa { get; set; } = "";
    public string ServiceType { get; set; } = "";
    public string ChargeUom { get; set; } = "";
    public string TruckId { get; set; } = "";
    public string DriverName { get; set; } = "";
    public bool MultiDrop { get; set; }
    public bool MultiTrip { get; set; }
    public int? RitaseSequence { get; set; }
    public string? JobType { get; set; }
    public int? StartingPoint { get; set; }
}

public sealed class ExternalJobOrder
{
    public string CustomerGroup { get; set; } = "";
    public string WarehouseCode { get; set; } = "";
    public string InvoiceNo { get; set; } = "";
    public string ConsigneeCode { get; set; } = "";
    public DateTime? PickupDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public string TruckSize { get; set; } = "";
    public string ServiceModa { get; set; } = "";
    public string ServiceType { get; set; } = "";
    public string ChargeUom { get; set; } = "";
    public decimal? TotalPackages { get; set; }
    public int? PalletConsume { get; set; }
    public int? PalletDelivery { get; set; }
    public DateTime? DoReceiveDate { get; set; }
    public string? DoReceiveTime { get; set; }
    public string? PackingType { get; set; }
    public string? Remark { get; set; }
    public bool IsB2C { get; set; }
    public int DropSequence { get; set; }
    public byte? FlagEmptyReturn { get; set; }
    public byte? FlagReturnCargo { get; set; }
    public byte? FlagOvernight { get; set; }
    public byte? FlagCancellation { get; set; }
    public byte? FlagDifferentArea { get; set; }
    public List<ExternalJobItem> Items { get; set; } = new();
}

public sealed class ExternalJobItem
{
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? Unit { get; set; }
    public int? Length { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public decimal? Weight { get; set; }
    public int? Quantity { get; set; }
    public int? UnitQuantity { get; set; }
    public int? PackageQuantity { get; set; }
    public string? Address { get; set; }
}
