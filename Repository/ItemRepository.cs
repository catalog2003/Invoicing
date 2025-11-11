using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface IItemRepository
    {
        Task<IEnumerable<ItemDto>> AddItem(IEnumerable<ItemDto> items);
        Task<IEnumerable<ItemDto>> UpdateItem(IEnumerable<ItemDto> items);
        Task<ItemDto> GetItemById(int id);
        Task<IEnumerable<ItemDto>> GetItems();
        Task<IEnumerable<ItemDto>> GetItemsByInvoice(int invoiceId);
    }

    public class ItemRepository : EfRepository<TblItem, ItemDto>, IItemRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<ItemRepository> _logger;

        public ItemRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<ItemRepository> logger)
            : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<ItemDto>> AddItem(IEnumerable<ItemDto> items)
        {
            return await AddEntities(items);
        }

        public async Task<IEnumerable<ItemDto>> UpdateItem(IEnumerable<ItemDto> items)
        {
            return await UpdateEntities(items);
        }

        public async Task<ItemDto> GetItemById(int id)
        {
            return await GetOne(x => x.Id == id);
        }

        public async Task<IEnumerable<ItemDto>> GetItems()
        {
            return await GetMany(x => x.IsActive == true);
        }

        public async Task<IEnumerable<ItemDto>> GetItemsByInvoice(int invoiceId)
        {
            return await GetMany(x => x.InvoiceId == invoiceId && x.IsActive == true);
        }
    }
}
