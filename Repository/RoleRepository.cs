using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface IRoleRepository
    {
        Task<IEnumerable<RoleDto>> AddRole(IEnumerable<RoleDto> role);
        Task<IEnumerable<RoleDto>> UpdateRole(IEnumerable<RoleDto> role);
        Task<RoleDto> GetRoleById(int id);
        Task<RoleDto> GetRoleByName(string name);
        Task<IEnumerable<RoleDto>> GetRoles();
        Task<IEnumerable<RoleDto>> GetFilteredRole();
    }

    public class RoleRepository : EfRepository<TblRole, RoleDto>, IRoleRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<RoleRepository> _logger;

        public RoleRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<RoleRepository> logger) : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<RoleDto>> AddRole(IEnumerable<RoleDto> role)
        {
            return await AddEntities(role);
        }
        
        public async Task<IEnumerable<RoleDto>> UpdateRole(IEnumerable<RoleDto> role)
        {
            return await UpdateEntities(role);
        }
        
        public async Task<RoleDto> GetRoleById(int id)
        {
            return await GetOne(x => x.IsActive == true && x.Id == id);
        }
        
        public async Task<RoleDto> GetRoleByName(string name)
        {
            return await GetOne(x => x.IsActive == true && x.Name == name);
        }
      
        public async Task<IEnumerable<RoleDto>> GetRoles()
        {
            return await GetMany(x => x.IsActive == true);
        }
        
        public async Task<IEnumerable<RoleDto>> GetFilteredRole()
        {
            return await GetMany(x => x.IsActive == true && x.Name != "Admin");
        }
    }
}
