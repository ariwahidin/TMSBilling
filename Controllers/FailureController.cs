
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMSBilling.Data;
using TMSBilling.Filters;
using TMSBilling.Models;

[SessionAuthorize]
public class FailureController : Controller
{
    private readonly AppDbContext _context;

    public FailureController(AppDbContext context)
    {
        _context = context;
    }

    // =========================================================
    // INDEX
    // =========================================================

    public IActionResult Index()
    {
        var list = _context.Failures
            .Include(f => f.FailureType)
            .OrderBy(f => f.failure_code)
            .ToList();

        return View(list);
    }

    // =========================================================
    // FORM GET
    // =========================================================

    [HttpGet]
    public IActionResult Form(int? id)
    {
        ViewBag.FailureTypes = _context.FailureTypes
            .OrderBy(ft => ft.failure_type_code)
            .ToList();

        if (id == null)
        {
            return PartialView("_Form", new Failure
            {
                failure_code = string.Empty
            });
        }

        var data = _context.Failures
            .FirstOrDefault(o => o.id == id);

        if (data == null)
            return NotFound();

        return PartialView("_Form", data);
    }

    // =========================================================
    // FORM POST
    // =========================================================

    [HttpPost]
    public IActionResult Form(Failure model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Invalid form data." });

        if (string.IsNullOrWhiteSpace(model.failure_code))
        {
            return BadRequest(new
            {
                message = "Failure Code is required."
            });
        }

        model.failure_code = model.failure_code.Trim();

        var username = HttpContext.Session.GetString("username")
                       ?? "System";

        var existing = model.id > 0
            ? _context.Failures.FirstOrDefault(o => o.id == model.id)
            : null;

        if (model.id > 0 && existing == null)
            return NotFound();

        bool duplicate = _context.Failures.Any(v =>
            v.failure_code == model.failure_code &&
            v.id != model.id);

        if (duplicate)
        {
            return BadRequest(new
            {
                message = "Failure Code already exists."
            });
        }

        if (existing == null)
        {
            model.entryuser = username;
            model.entrydate = DateTime.Now;

            _context.Failures.Add(model);
        }
        else
        {
            existing.failure_code = model.failure_code;
            existing.failure_name = model.failure_name;
            existing.failure_description = model.failure_description;
            existing.failure_type_id = model.failure_type_id;

            existing.status_code = model.status_code;
            existing.reason_code = model.reason_code;

            existing.updateuser = username;
            existing.updatedate = DateTime.Now;
        }

        _context.SaveChanges();

        return Ok();
    }

    // =========================================================
    // DELETE
    // =========================================================

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var data = _context.Failures
            .FirstOrDefault(o => o.id == id);

        if (data == null)
            return NotFound();

        _context.Failures.Remove(data);
        _context.SaveChanges();

        return Ok();
    }

    // =========================================================
    // UPLOAD EXCEL
    // uploadType = ADD / EDIT
    // =========================================================

    [HttpPost]
    public IActionResult Upload(IFormFile file, string uploadType)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "File not found or empty."
            });
        }

        uploadType = (uploadType ?? "").Trim().ToUpperInvariant();

        if (uploadType != "ADD" && uploadType != "EDIT")
        {
            return BadRequest(new
            {
                message = "Invalid upload type. Use ADD or EDIT."
            });
        }

        if (!Path.GetExtension(file.FileName)
            .Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Only .xlsx files are supported."
            });
        }

        var added = new List<string>();
        var updated = new List<string>();
        var skippedExisting = new List<string>();
        var skippedDuplicateInFile = new List<string>();
        var notFound = new List<string>();
        var invalid = new List<string>();

        var username = HttpContext.Session.GetString("username")
                       ?? "System";

        var now = DateTime.Now;

        try
        {
            using var stream = new MemoryStream();
            file.CopyTo(stream);

            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheet(1);
            var rows = worksheet.RangeUsed()?.RowsUsed()
                .Skip(1)
                .ToList();

            if (rows == null || rows.Count == 0)
            {
                return BadRequest(new
                {
                    message = "Excel file is empty or contains no data."
                });
            }

            // Load existing Failure records
            var existingFailures = _context.Failures.ToList();

            var existingLookup = new Dictionary<string, Failure>(
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var failure in existingFailures)
            {
                if (!string.IsNullOrWhiteSpace(failure.failure_code))
                {
                    var key = failure.failure_code.Trim();

                    if (!existingLookup.ContainsKey(key))
                        existingLookup.Add(key, failure);
                }
            }

            // Load Failure Type lookup
            var failureTypes = _context.FailureTypes
                .Where(ft => ft.failure_type_code != null)
                .ToList();

            var failureTypeLookup = new Dictionary<string, int>(
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var type in failureTypes)
            {
                var key = type.failure_type_code!.Trim();

                if (!failureTypeLookup.ContainsKey(key))
                    failureTypeLookup.Add(key, type.id);
            }

            // Detect duplicate within Excel
            var seenInFile = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                foreach (var row in rows)
                {
                    // Excel column mapping
                    var failureCode = row.Cell(1).GetString().Trim();
                    var failureName = row.Cell(2).GetString().Trim();
                    var failureDesc = row.Cell(3).GetString().Trim();
                    var failureTypeCode = row.Cell(4).GetString().Trim();
                    var statusCode = row.Cell(5).GetString().Trim();
                    var reasonCode = row.Cell(6).GetString().Trim();

                    // Ignore completely empty rows
                    if (string.IsNullOrWhiteSpace(failureCode))
                        continue;

                    var errors = new List<string>();

                    // Required field
                    if (failureCode.Length > 50)
                        errors.Add("Failure Code exceeds 50 characters");

                    if (failureName.Length > 100)
                        errors.Add("Failure Name exceeds 100 characters");

                    if (failureDesc.Length > 200)
                        errors.Add("Description exceeds 200 characters");

                    // Resolve Failure Type
                    int? resolvedTypeId = null;

                    if (!string.IsNullOrWhiteSpace(failureTypeCode))
                    {
                        if (failureTypeLookup.TryGetValue(
                            failureTypeCode, out int typeId))
                        {
                            resolvedTypeId = typeId;
                        }
                        else
                        {
                            errors.Add(
                                $"Failure Type '{failureTypeCode}' not found"
                            );
                        }
                    }

                    if (errors.Any())
                    {
                        invalid.Add(
                            $"{failureCode} ({string.Join(", ", errors)})"
                        );
                        continue;
                    }

                    // Check duplicate within Excel
                    if (!seenInFile.Add(failureCode))
                    {
                        skippedDuplicateInFile.Add(failureCode);
                        continue;
                    }

                    // =================================================
                    // ADD MODE
                    // =================================================

                    if (uploadType == "ADD")
                    {
                        if (existingLookup.ContainsKey(failureCode))
                        {
                            skippedExisting.Add(failureCode);
                            continue;
                        }

                        var newFailure = new Failure
                        {
                            failure_code = failureCode,
                            failure_name = NullIfEmpty(failureName),
                            failure_description = NullIfEmpty(failureDesc),
                            failure_type_id = resolvedTypeId,

                            status_code = NullIfEmpty(statusCode),
                            reason_code = NullIfEmpty(reasonCode),

                            entryuser = username,
                            entrydate = now
                        };

                        _context.Failures.Add(newFailure);

                        added.Add(failureCode);
                    }

                    // =================================================
                    // EDIT MODE
                    // =================================================

                    else if (uploadType == "EDIT")
                    {
                        if (!existingLookup.TryGetValue(
                            failureCode, out var existing))
                        {
                            notFound.Add(failureCode);
                            continue;
                        }

                        // Update existing record
                        existing.failure_name = NullIfEmpty(failureName);
                        existing.failure_description = NullIfEmpty(failureDesc);
                        existing.failure_type_id = resolvedTypeId;

                        existing.status_code = NullIfEmpty(statusCode);
                        existing.reason_code = NullIfEmpty(reasonCode);

                        existing.updateuser = username;
                        existing.updatedate = now;

                        updated.Add(failureCode);
                    }
                }

                _context.SaveChanges();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                message = "Failed to process Excel file: " + ex.Message
            });
        }

        return Ok(new
        {
            uploadType,

            totalProcessed =
                added.Count +
                updated.Count +
                skippedExisting.Count +
                skippedDuplicateInFile.Count +
                notFound.Count +
                invalid.Count,

            added,
            updated,
            skippedExisting,
            skippedDuplicateInFile,
            notFound,
            invalid
        });
    }

    // =========================================================
    // HELPER
    // =========================================================

    private static string? NullIfEmpty(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // =========================================================
    // DOWNLOAD TEMPLATE
    // =========================================================

    [HttpGet]
    public IActionResult DownloadTemplate()
    {
        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Failure Template");

        string[] headers =
        {
            "Failure Code",
            "Failure Name",
            "Description",
            "Failure Type Code",
            "Status Code",
            "Reason Code"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(1, i + 1);

            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        // Sample data
        worksheet.Cell(2, 1).Value = "ENG001";
        worksheet.Cell(2, 2).Value = "Engine Overheat";
        worksheet.Cell(2, 3).Value = "Engine temperature exceeds limit";
        worksheet.Cell(2, 4).Value = "ELECTRICAL";
        worksheet.Cell(2, 5).Value = "S09";
        worksheet.Cell(2, 6).Value = "O02";

        worksheet.SheetView.FreezeRows(1);
        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "FailureUploadTemplate.xlsx"
        );
    }

    // =========================================================
    // DOWNLOAD MASTER
    // Download all existing Failure records for EDIT
    // =========================================================

    [HttpGet]
    public IActionResult DownloadMaster()
    {
        var failures = _context.Failures
            .Include(f => f.FailureType)
            .OrderBy(f => f.failure_code)
            .ToList();

        using var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("Failure Master");

        string[] headers =
        {
            "Failure Code",
            "Failure Name",
            "Description",
            "Failure Type Code",
            "Status Code",
            "Reason Code"
        };

        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(1, i + 1);

            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            cell.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;
        }

        int rowNumber = 2;

        foreach (var failure in failures)
        {
            worksheet.Cell(rowNumber, 1).Value =
                failure.failure_code ?? "";

            worksheet.Cell(rowNumber, 2).Value =
                failure.failure_name ?? "";

            worksheet.Cell(rowNumber, 3).Value =
                failure.failure_description ?? "";

            worksheet.Cell(rowNumber, 4).Value =
                failure.FailureType?.failure_type_code ?? "";

            worksheet.Cell(rowNumber, 5).Value =
                failure.status_code ?? "";

            worksheet.Cell(rowNumber, 6).Value =
                failure.reason_code ?? "";

            rowNumber++;
        }

        worksheet.SheetView.FreezeRows(1);
        worksheet.RangeUsed().SetAutoFilter();
        worksheet.Columns().AdjustToContents();

        // Limit extremely wide columns
        foreach (var column in worksheet.ColumnsUsed())
        {
            if (column.Width > 50)
                column.Width = 50;
        }

        using var stream = new MemoryStream();

        workbook.SaveAs(stream);
        stream.Position = 0;

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"FailureMaster_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
        );
    }
}
