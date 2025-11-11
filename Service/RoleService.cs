using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface IRoleService
    {
        Task<int> CreateRole(RoleDto role);
        Task<int> UpdateRole(RoleDto role);
        Task<IEnumerable<RoleDto>> GetRole();
    }

    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;

        }
        
        public async Task<int> CreateRole(RoleDto role)
        {
            List<RoleDto> list = new List<RoleDto>();

            if (role != null)
            {
                var existingName = await _roleRepository.GetRoleByName(role.Name);
                if (existingName.Id > 0)
                {
                    return -1;
                }

                role.IsActive = true;
                role.CreatedAt = DateTime.Now;
                list.Add(role);
                var result = await _roleRepository.AddRole(list);

                return 1;
            }

            return 0;
        }

        public async Task<int> UpdateRole(RoleDto role)
        {

            List<RoleDto> list = new List<RoleDto>();
            var existing = await _roleRepository.GetRoleById(role.Id);
            if (existing.Id > 0)
            {
                var existingName = await _roleRepository.GetRoleByName(role.Name);
                if (existingName.Id > 0 && existingName.Id != role.Id)
                {
                    return -1;
                }

                RoleDto item = new()
                {
                    Id = existing.Id,
                    Name = role.Name ?? existing.Name,
                    IsActive = role.IsActive ?? existing.IsActive,
                    CreatedAt = existing.CreatedAt,
                    CreatedBy = existing.CreatedBy,
                    UpdatedAt = DateTime.Now,
                    UpdatedBy = role.UpdatedBy,
                };

                list.Add(item);
                var result = await _roleRepository.UpdateRole(list);

                if (result.First().IsActive == false)
                {
                    return 2;
                }
                else if (result != null)
                {
                    return 1;
                }

                return 0;
            }

            return 0;

        }

        public async Task<IEnumerable<RoleDto>> GetRole()
        {
            var role = await _roleRepository.GetRoles();
            var result = from r in role
                         select new RoleDto
                         {
                             Id = r.Id,
                             Name = r.Name,
                             IsActive = r.IsActive,
                             CreatedAt = r.CreatedAt,
                             CreatedBy = r.CreatedBy,
                             UpdatedAt = r.UpdatedAt,
                             UpdatedBy = r.UpdatedBy,
                         };
            return result;
        }

    }
}
