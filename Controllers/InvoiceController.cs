using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMSBilling.Data;
using TMSBilling.Filters;
using TMSBilling.Services;
using TMSBilling.ViewModels.Invoicing;
namespace TMSBilling.Controllers;

[SessionAuthorize]
public class InvoiceController : Controller {
 private readonly AppDbContext _db; private readonly InvoiceService _svc;
 public InvoiceController(AppDbContext db,InvoiceService svc){_db=db;_svc=svc;}
 private string UserName=>HttpContext.Session.GetString("username")??"System";
 [HttpGet] public async Task<IActionResult> Index(string? type,string? status,string? q){var query=_db.InvoiceHeaders.AsNoTracking().AsQueryable();if(type is "AR" or "AP")query=query.Where(x=>x.InvoiceType==type);if(!string.IsNullOrWhiteSpace(status))query=query.Where(x=>x.Status==status);if(!string.IsNullOrWhiteSpace(q))query=query.Where(x=>x.InvoiceNo.Contains(q)||x.PartyCode.Contains(q)||x.PartyName.Contains(q));ViewBag.Type=type;ViewBag.Status=status;ViewBag.Q=q;return View(await query.OrderByDescending(x=>x.InvoiceDate).ThenByDescending(x=>x.Id).Take(500).ToListAsync());}
 [HttpGet] public IActionResult Create(string type="AR"){if(type is not ("AR" or "AP"))type="AR";return View(new InvoiceCreateVm{InvoiceType=type});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Create(InvoiceCreateVm vm){if(!ModelState.IsValid)return View(vm);try{var id=await _svc.CreateDraftAsync(vm,UserName);TempData["Success"]="Draft invoice tersimpan.";return RedirectToAction(nameof(Details),new{id});}catch(Exception ex){ModelState.AddModelError("",ex.Message);return View(vm);}}
 [HttpGet] public async Task<IActionResult> Details(long id){var h=await _db.InvoiceHeaders.AsNoTracking().Include(x=>x.Details).ThenInclude(x=>x.Sources).SingleOrDefaultAsync(x=>x.Id==id);if(h==null)return NotFound();ViewBag.Paid=await _svc.PaidAsync(id);ViewBag.Due=h.GrandTotal-(decimal)ViewBag.Paid;return View(h);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Post(long id){try{await _svc.PostAsync(id,UserName);TempData["Success"]="Invoice diposting.";}catch(Exception ex){TempData["Error"]=ex.Message;}return RedirectToAction(nameof(Details),new{id});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Void(long id,string reason){try{await _svc.VoidAsync(id,reason,UserName);TempData["Success"]="Invoice di-void.";}catch(Exception ex){TempData["Error"]=ex.Message;}return RedirectToAction(nameof(Details),new{id});}
 [HttpGet] public async Task<IActionResult> Payment(long id){var h=await _db.InvoiceHeaders.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==id);if(h==null)return NotFound();if(h.Status is not ("POSTED" or "PARTIALLY_PAID"))return BadRequest("Invoice belum dapat menerima pembayaran.");ViewBag.Invoice=h;ViewBag.Due=await _svc.DueAsync(id);return View(new PaymentCreateVm{InvoiceId=id,AllocatedAmount=await _svc.DueAsync(id)});}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Payment(PaymentCreateVm vm){try{var id=await _svc.PayAsync(vm.InvoiceId,vm,UserName);TempData["Success"]=$"Payment berhasil dicatat. ID: {id}";return RedirectToAction(nameof(Details),new{id=vm.InvoiceId});}catch(Exception ex){ModelState.AddModelError("",ex.Message);ViewBag.Invoice=await _db.InvoiceHeaders.AsNoTracking().SingleOrDefaultAsync(x=>x.Id==vm.InvoiceId);ViewBag.Due=await _svc.DueAsync(vm.InvoiceId);return View(vm);}}
}
