using Invoicing.Models;
using Invoicing.Service;
using log4net;
using Microsoft.AspNetCore.Mvc;

namespace Invoicing.Controllers
{
    [Route("Company")]
    public class CompanyController : Controller
    {
        private readonly ICompanyService _companyService;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(CompanyController));

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }
    

    
   
            

            [HttpGet("Index")]
            public IActionResult Index()
            {
                return View(); // will load Views/Labour/Index.cshtml
            }

            [HttpGet("Create")]
            public IActionResult Create()
            {
                return View(); // will load Views/Labour/Create.cshtml
            }

            [HttpGet("Edit/{id}")]
            public IActionResult Edit(int id)
            {
                ViewBag.CompanyId = id;
                return View(); // will load Views/Labour/Edit.cshtml
            }

            [HttpGet("GetCompanies")]
            public async Task<JsonResult> GetCompanies()
            {
                try
                {
                    var Companies = await _companyService.GetCompanies();
                    return Json(Companies);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    return Json(new { Status = false, Message = ex.Message });
                }
            }

            [HttpGet("GetCompanyById/{id}")]
            public async Task<JsonResult> GetCompanyById(int id)
            {
                try
                {
                    var company = await _companyService.GetCompanyById(id);
                    return Json(company);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    return Json(new { Status = false, Message = ex.Message });
                }
            }

            [HttpPost("AddCompany")]
            public async Task<JsonResult> AddCompany([FromBody] CompanyDto company)
            {
                try
                {
                    company.CreatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                    var result = await _companyService.AddCompany(company);
                    return Json(result);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    return Json(new { Status = false, Message = ex.Message });
                }
            }

            [HttpPost("UpdateCompany")]
            public async Task<JsonResult> UpdateCompany([FromBody] CompanyDto company)
            {
                try
                {
                    company.UpdatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                    var result = await _companyService.UpdateCompany(company);
                    return Json(result);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    return Json(new { Status = false, Message = ex.Message });
                }
            }

            [HttpPost("DeleteCompany")]
            public async Task<JsonResult> DeleteCompany([FromBody] int id)
            {
                try
                {
                    var result = await _companyService.DeleteCompany(id);
                    return Json(result);
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                    return Json(new { Status = false, Message = ex.Message });
                }
            }
        }
    }


