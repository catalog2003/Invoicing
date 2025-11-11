using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface IMenuRepository
    {
        Task<IEnumerable<MenuDto>> GetMenu();
        Task<IEnumerable<MenuDto>> GetMenuWithParents();
    }

    public class MenuRepository : EfRepository<TblMenu, MenuDto>, IMenuRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<MenuRepository> _logger;

        public MenuRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<MenuRepository> logger) : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<IEnumerable<MenuDto>> GetMenu()
        {
            return await GetMany(x => x.ParentId != null &&  x.IsActive == true);
        }
        public async Task<IEnumerable<MenuDto>> GetMenuWithParents()
        {
            return await GetMany(x => x.Id > 0 && x.IsActive == true);
        }
    }
}
