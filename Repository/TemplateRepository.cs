using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface ITemplateRepository
    {
        Task<IEnumerable<TemplateDto>> AddTemplate(IEnumerable<TemplateDto> templates);
        Task<IEnumerable<TemplateDto>> UpdateTemplate(IEnumerable<TemplateDto> templates);
        Task<TemplateDto> GetTemplateById(int id);
        Task<IEnumerable<TemplateDto>> GetTemplates();
    }

    public class TemplateRepository : EfRepository<TblTemplate, TemplateDto>, ITemplateRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<TemplateRepository> _logger;

        public TemplateRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<TemplateRepository> logger)
            : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<TemplateDto>> AddTemplate(IEnumerable<TemplateDto> templates)
            => await AddEntities(templates);

        public async Task<IEnumerable<TemplateDto>> UpdateTemplate(IEnumerable<TemplateDto> templates)
            => await UpdateEntities(templates);

        public async Task<TemplateDto> GetTemplateById(int id)
            => await GetOne(x => x.Id == id);

        public async Task<IEnumerable<TemplateDto>> GetTemplates()
            => await GetMany(x => x.IsActive == true);
    }
}
