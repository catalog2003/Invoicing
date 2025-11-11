using Invoicing.Models;
using Invoicing.Service;
using log4net;
using Microsoft.AspNetCore.Mvc;

namespace Invoicing.Controllers
{
    [Route("Template")]
    public class TemplateController : Controller
    {
        private readonly ITemplateService _service;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(TemplateController));

        public TemplateController(ITemplateService service)
        {
            _service = service;
        }

        [HttpGet("Index")]
        public IActionResult Index() => View();

        [HttpGet("GetTemplates")]
        public async Task<JsonResult> GetTemplates()
        {
            try
            {
                var templates = await _service.GetTemplates();
                return Json(templates);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpGet("GetTemplateById/{id}")]
        public async Task<JsonResult> GetTemplateById(int id)
        {
            try
            {
                var template = await _service.GetTemplateById(id);
                return Json(template);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("AddTemplate")]
        public async Task<JsonResult> AddTemplate([FromBody] TemplateDto template)
        {
            try
            {
                template.CreatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                var result = await _service.AddTemplate(template);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("UpdateTemplate")]
        public async Task<JsonResult> UpdateTemplate([FromBody] TemplateDto template)
        {
            try
            {
                template.UpdatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                var result = await _service.UpdateTemplate(template);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("DeleteTemplate")]
        public async Task<JsonResult> DeleteTemplate([FromBody] int id)
        {
            try
            {
                var result = await _service.DeleteTemplate(id);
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
