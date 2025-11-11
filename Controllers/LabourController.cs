using log4net;
using Microsoft.AspNetCore.Mvc;
using Invoicing.Models;
using Invoicing.Service;

namespace Invoicing.Controllers
{
    [Route("Labour")]
    public class LabourController : Controller
    {
        private readonly ILabourService _labourService;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(LabourController));

        public LabourController(ILabourService labourService)
        {
            _labourService = labourService;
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
            ViewBag.LabourId = id;
            return View(); // will load Views/Labour/Edit.cshtml
        }

        [HttpGet("GetLabours")]
        public async Task<JsonResult> GetLabours()
        {
            try
            {
                var labours = await _labourService.GetLabours();
                return Json(labours);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpGet("GetLabourById/{id}")]
        public async Task<JsonResult> GetLabourById(int id)
        {
            try
            {
                var labour = await _labourService.GetLabourById(id);
                return Json(labour);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("AddLabour")]
        public async Task<JsonResult> AddLabour([FromBody] LabourDto labour)
        {
            try
            {
                labour.CreatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                var result = await _labourService.AddLabour(labour);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("UpdateLabour")]
        public async Task<JsonResult> UpdateLabour([FromBody] LabourDto labour)
        {
            try
            {
                labour.UpdatedBy = int.Parse(Request.Cookies["UserId"] ?? "0");
                var result = await _labourService.UpdateLabour(labour);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return Json(new { Status = false, Message = ex.Message });
            }
        }

        [HttpPost("DeleteLabour")]
        public async Task<JsonResult> DeleteLabour([FromBody] int id)
        {
            try
            {
                var result = await _labourService.DeleteLabour(id);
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
