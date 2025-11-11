using AutoMapper;
using Invoicing.Common;
using Invoicing.Entity;
using System.Linq.Expressions;
using Invoicing.Models;

namespace Invoicing.Repository
{
    public interface IUserRepository
    {
        Task<IEnumerable<UserDto>> Login(string userName, string passWord);
        Task<IEnumerable<UserDto>> ForgotPassword(string user);
        Task<IEnumerable<UserDto>> LoginDetails();
        Task<IEnumerable<UserDto>> GetAllUsers();
        Task<IEnumerable<UserDto>> AddUser(IEnumerable<UserDto> user);
        Task<IEnumerable<UserDto>> AddUsers(IEnumerable<UserDto> user);
        Task<IEnumerable<UserDto>> UpdateUser(IEnumerable<UserDto> user);
        Task<UserDto> GetUserById(int id);
        Task<IEnumerable<UserDto>> GetUserByUserId(long id);
        Task<IEnumerable<UserDto>> GetUserByIds(int[] ids);
        Task<UserDto> GetUserByEmail(string email);
        Task<PagedResult<UserDto>> GetUsers(Expression<Func<TblUser, bool>> criteria, int pageNumber, int pageSize, string search);
        Task<IEnumerable<UserDto>> GetUsersByIds(int?[] ids);
        Task<IEnumerable<UserDto>> GetUserByInfo(UserDto data);
        Task<IEnumerable<UserDto>> UpdateUserbyColumn(IEnumerable<UserDto> data, string[] columns);
    }

    public class UserRepository : EfRepository<TblUser, UserDto>, IUserRepository
    {
        private readonly InvoicingDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(InvoicingDbContext dbContext, IMapper mapper, ILogger<UserRepository> logger) : base(dbContext, mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<UserDto>> Login(string userName, string passWord)
        {
            return (await GetMany(x => x.IsActive == true && (x.Name.Equals(userName) || x.Email.Equals(userName)) && x.Password.Equals(passWord)));

        }
        
        public async Task<IEnumerable<UserDto>> ForgotPassword(string user)
        {
            var result = await GetMany(x => x.IsActive == true && x.Email.Equals(user));
            return result;
        }
     
        public async Task<IEnumerable<UserDto>> LoginDetails()
        {
            return (await GetMany(x => x.IsActive == true));

        }

        public async Task<IEnumerable<UserDto>> GetAllUsers()
        {
            return await GetMany(x => x.IsActive == true);

        }

        public async Task<IEnumerable<UserDto>> AddUser(IEnumerable<UserDto> user)
        {
            return await AddEntitiesNotMap(user);
        }

        public async Task<IEnumerable<UserDto>> AddUsers(IEnumerable<UserDto> user)
        {
            return await AddEntitiesNotMap(user);
        }
      
        public async Task<IEnumerable<UserDto>> UpdateUser(IEnumerable<UserDto> user)
        {
            return await UpdateEntities(user);
        }
       
        public async Task<UserDto> GetUserById(int id)
        {
            return await GetOne(x => x.Id == id);
        }
       
        public async Task<IEnumerable<UserDto>> GetUserByUserId(long id)
        {
            return await GetMany(x => x.Id == id && x.IsActive == true);
        }
      
        public async Task<IEnumerable<UserDto>> GetUserByIds(int[] ids)
        {
            return await GetMany(x => ids.Contains(x.Id));
        }
       
        public async Task<UserDto> GetUserByEmail(string email)
        {
            return await GetOne(x => x.IsActive == true && x.Email == email);
        }
       
        public async Task<PagedResult<UserDto>> GetUsers(Expression<Func<TblUser, bool>> criteria, int pageNumber, int pageSize, string search)
        {

            try
            {
                var filters = new List<FilterRule>
                {
                     new FilterRule { Field = "IsActive", Operator = "eq", Value = true }
                };
                List<Expression<Func<TblUser, object>>> includes = new();
                includes.Add(x => x.Role);
                var spec = new BaseSpecification<TblUser>(criteria, includes);
                var orderSpec = OrderSpecification<TblUser, object>.Build("Id", true);

                var pageSpec = new PageSpecification(pageSize, pageNumber);

                var data = await ListAsync(spec, orderSpec, pageSpec, _dbContext, filters, null);

                var result = _mapper.Map<TblUser[], UserDto[]>(data.ToArray()).ToList();

                PagedResult<UserDto> paged = new PagedResult<UserDto>(result, pageSpec.TotalRecords, pageNumber, pageSize, null);

                return paged;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUsers");
                return new PagedResult<UserDto>(Enumerable.Empty<UserDto>(), 0, pageNumber, pageSize, $"{ex.Message}{Environment.NewLine}{ex.InnerException?.Message}");

            }
        }
        public async Task<IEnumerable<UserDto>> GetUsersByIds(int?[] ids)
        {
            return await GetMany(x => ids.Contains(x.Id));
        }

        public async Task<IEnumerable<UserDto>> GetUserByInfo(UserDto data)
        {
            return await GetMany(x => x.Name.ToLower() == data.Name.ToLower() && x.ContactNo == data.ContactNo && x.Email == data.Email && x.IsActive == true);
        }
        
        public async Task<IEnumerable<UserDto>> UpdateUserbyColumn(IEnumerable<UserDto> data, string[] columns)
        {
            return await UpdateEntitiesByColumns(data, columns);
        }
    }
}
