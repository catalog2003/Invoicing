using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{

    public interface ICompanyRepository
    {
        Task<IEnumerable<CompanyDto>> AddCompany(IEnumerable<CompanyDto> company);
        Task<IEnumerable<CompanyDto>> UpdateCompany(IEnumerable<CompanyDto> company);
        Task<CompanyDto> GetCompanyById(int id);
        Task<IEnumerable<CompanyDto>> GetCompanies();
        Task<IEnumerable<CompanyDto>> GetCompaniesByUser(int userId);
    }

        public class CompanyRepository : EfRepository<TblCompany, CompanyDto>, ICompanyRepository
        {
            private readonly InvoicingDbContext _dbContext;
            private readonly IMapper _mapper;
            private readonly ILogger<CompanyRepository> _logger;

            public CompanyRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<CompanyRepository> logger) : base(dbContext, mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
                _logger = logger;
            }

            public async Task<IEnumerable<CompanyDto>> AddCompany(IEnumerable<CompanyDto> company)
            {
                return await AddEntities(company);
            }

            public async Task<IEnumerable<CompanyDto>> UpdateCompany(IEnumerable<CompanyDto> company)
            {
                return await UpdateEntities(company);
            }

            public async Task<CompanyDto> GetCompanyById(int id)
            {
                return await GetOne(x => x.Id == id);
            }

            public async Task<IEnumerable<CompanyDto>> GetCompanies()
            {
                return await GetMany(x => x.IsActive == true);
            }

            public async Task<IEnumerable<CompanyDto>> GetCompaniesByUser(int userId)
            {
                return await GetMany(x => x.IsActive == true && x.CreatedBy == userId);
            }


        }
    }

