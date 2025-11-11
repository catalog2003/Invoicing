using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface ILabourRepository
    {
        Task<IEnumerable<LabourDto>> AddLabour(IEnumerable<LabourDto> labour);
        Task<IEnumerable<LabourDto>> UpdateLabour(IEnumerable<LabourDto> labour);
        Task<LabourDto> GetLabourById(int id);
        Task<IEnumerable<LabourDto>> GetLabours();
        Task<IEnumerable<LabourDto>> GetLaboursByUser(int userId);
        Task<IEnumerable<LabourDto>> GetLaboursByIds(int[] ids);
    }

    public class LabourRepository : EfRepository<TblLabour, LabourDto>, ILabourRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<LabourRepository> _logger;

        public LabourRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<LabourRepository> logger) : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<LabourDto>> AddLabour(IEnumerable<LabourDto> labour)
        {
            return await AddEntities(labour);
        }

        public async Task<IEnumerable<LabourDto>> UpdateLabour(IEnumerable<LabourDto> labour)
        {
            return await UpdateEntities(labour);
        }

        public async Task<LabourDto> GetLabourById(int id)
        {
            return await GetOne(x => x.Id == id);
        }

        public async Task<IEnumerable<LabourDto>> GetLabours()
        {
            return await GetMany(x => x.IsActive == true);
        }

        public async Task<IEnumerable<LabourDto>> GetLaboursByUser(int userId)
        {
            return await GetMany(x => x.IsActive == true && x.CreatedBy == userId);
        }

        public async Task<IEnumerable<LabourDto>> GetLaboursByIds(int[] ids)
        {
            return await GetMany(x => ids.Contains(x.Id) && x.IsActive == true);
        }
    }
}