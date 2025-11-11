using log4net;
using Microsoft.AspNetCore.Mvc;
using Invoicing.Models;
using Invoicing.Service;

namespace Invoicing.Controllers
{
    [Route("Item")]
    public class ItemController : Controller
    {
        private readonly IItemService _itemService;
        private static readonly ILog _logger = LogManager.GetLogger(typeof(ItemController));

        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet("Index")]
        public IActionResult Index() => View();

        [HttpGet("Create")]
        public IActionResult Create() => View();

        [HttpGet("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            ViewBag.ItemId = id;
            return View();
        }

        [HttpGet("GetItems")]
        public async Task<JsonResult> GetItems()
        {
            var items = await _itemService.GetItems();
            return Json(items);
        }

        [HttpGet("GetItemById/{id}")]
        public async Task<JsonResult> GetItemById(int id)
        {
            var item = await _itemService.GetItemById(id);
            return Json(item);
        }

        [HttpPost("AddItem")]
        public async Task<JsonResult> AddItem([FromBody] ItemDto item)
        {
            var result = await _itemService.AddItem(item);
            return Json(result);
        }

        [HttpPost("UpdateItem")]
        public async Task<JsonResult> UpdateItem([FromBody] ItemDto item)
        {
            var result = await _itemService.UpdateItem(item);
            return Json(result);
        }

        [HttpPost("DeleteItem")]
        public async Task<JsonResult> DeleteItem([FromBody] int id)
        {
            var result = await _itemService.DeleteItem(id);
            return Json(result);
        }
    }
}
