using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetItems();
        Task<ItemDto> GetItemById(int id);
        Task<IEnumerable<ItemDto>> GetItemsByInvoice(int invoiceId);
        Task<dynamic> AddItem(ItemDto item);
        Task<dynamic> UpdateItem(ItemDto item);
        Task<dynamic> DeleteItem(int id);
    }

    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;
        private readonly ILogger<ItemService> _logger;

        public ItemService(IItemRepository itemRepository, ILogger<ItemService> logger)
        {
            _itemRepository = itemRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<ItemDto>> GetItems()
        {
            return await _itemRepository.GetItems();
        }

        public async Task<ItemDto> GetItemById(int id)
        {
            return await _itemRepository.GetItemById(id);
        }

        public async Task<IEnumerable<ItemDto>> GetItemsByInvoice(int invoiceId)
        {
            return await _itemRepository.GetItemsByInvoice(invoiceId);
        }

        public async Task<dynamic> AddItem(ItemDto item)
        {
            try
            {
                item.CreatedAt = DateTime.Now;
                item.IsActive = true;

                var result = await _itemRepository.AddItem(new List<ItemDto> { item });
                return new { Status = true, Message = "Item added successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding item");
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> UpdateItem(ItemDto item)
        {
            try
            {
                item.UpdatedAt = DateTime.Now;
                var result = await _itemRepository.UpdateItem(new List<ItemDto> { item });
                return new { Status = true, Message = "Item updated successfully" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating item");
                return new { Status = false, Message = ex.Message };
            }
        }

        public async Task<dynamic> DeleteItem(int id)
        {
            try
            {
                var item = await _itemRepository.GetItemById(id);
                if (item != null)
                {
                    item.IsActive = false;
                    item.UpdatedAt = DateTime.Now;
                    await _itemRepository.UpdateItem(new List<ItemDto> { item });
                    return new { Status = true, Message = "Item deleted successfully" };
                }
                return new { Status = false, Message = "Item not found" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting item");
                return new { Status = false, Message = ex.Message };
            }
        }
    }
}
