using Invoicing.Models;
using Invoicing.Service;
using log4net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invoicing.Controllers
{
    [Route("Invoice")]
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(InvoiceController));
    
        private readonly ICompanyService _companyService;
        private readonly ILabourService _labourService;
        private readonly ITemplateService _templateService;
        public InvoiceController(
            IInvoiceService invoiceService,
            ICompanyService companyService,
            ILabourService labourService,
            ITemplateService templateService)
        {
            _invoiceService = invoiceService;
            _companyService = companyService;
            _labourService = labourService;
            _templateService = templateService;
        }

        [HttpGet("Index")]
        public IActionResult Index() => View();

        [HttpGet("Create")]
        public IActionResult Create() => View();

        [HttpGet("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            ViewBag.InvoiceId = id;
            return View();
        }

        [HttpGet("GetInvoices")]
        public async Task<JsonResult> GetInvoices()
        {
            var invoices = await _invoiceService.GetInvoices();
            return Json(invoices);
        }

        [HttpGet("GetInvoiceById/{id}")]
        public async Task<JsonResult> GetInvoiceById(int id)
        {
            var invoice = await _invoiceService.GetInvoiceById(id);
            return Json(invoice);
        }

        [HttpPost("AddInvoice")]
        public async Task<JsonResult> AddInvoice([FromBody] InvoiceDto invoice)
        {
            var result = await _invoiceService.AddInvoice(invoice);
            return Json(result);
        }

        [HttpPost("UpdateInvoice")]
        public async Task<JsonResult> UpdateInvoice([FromBody] InvoiceDto invoice)
        {
            var result = await _invoiceService.UpdateInvoice(invoice);
            return Json(result);
        }

        [HttpPost("DeleteInvoice")]
        public async Task<JsonResult> DeleteInvoice([FromBody] int id)
        {
            var result = await _invoiceService.DeleteInvoice(id);
            return Json(result);
        }
        [HttpGet("GetDropdownData")]
        public async Task<JsonResult> GetDropdownData()
        {
            try
            {
                var companies = await _companyService.GetCompanies(); // Make sure this service exists
                var labours = await _labourService.GetLabours();     // Make sure this service exists
                var templates = await _templateService.GetTemplates();

                return Json(new
                {
                    companies = companies,
                    labours = labours,
                    templates = templates
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }



    }
}
