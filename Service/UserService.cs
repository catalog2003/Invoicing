using Invoicing.Models;
using Invoicing.Repository;

namespace Invoicing.Service
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> Login(string userName, string passWord);
        Task<IEnumerable<UserDto>> ForgotPassword(string user);
        Task<string> AddUser(UserDto user, int flag);
        Task<PagedResult<UserDto>> GetUser(bool status, int pageNumber, int pageSize, string search);
        Task<UserDto> GetUserById(int id);
        Task<PagedResult<UserDto>> GetUserByRole(int pageNumber, int pageSize, string search);
        Task<int> AddUsers(UserDto data);
        Task<Int32> UpdateUsers(UserDto data);
        Task<long> UpdateUserbyColumn(UserDto data);
        Task<object> SyncUsersBulk();
    }
    public class UserService : IUserService
    {
        public readonly IUserRepository _user;
        public readonly IRoleRepository _roleRepository;
        public readonly IMenuRepository _menuRepository;
        public readonly IPermissionRepository _permissionRepository;
        public UserService(IUserRepository user, IRoleRepository roleRepository, IMenuRepository menuRepository, IPermissionRepository permissionRepository)
        {
            _user = user;
            _roleRepository = roleRepository;
            _menuRepository = menuRepository;
            _permissionRepository = permissionRepository;
        }
        
        public async Task<IEnumerable<UserDto>> Login(string userName, string passWord)
        {
            return await _user.Login(userName, passWord);
        }
        
        public async Task<IEnumerable<UserDto>> ForgotPassword(string user)
        {
            return await _user.ForgotPassword(user);
        }
        
        public async Task<string> AddUser(UserDto user, int flag)
        {

            List<UserDto> list = new List<UserDto>();

            if (flag == 0)
            {
                var existingName = await _user.GetUserByEmail(user.Email);
                if (existingName != null && existingName.Id != user.Id)
                {
                    return "User Already Exists with same Email.";
                }
                if (user != null)
                {
                    user.IsActive = true;
                    user.CreatedAt = DateTime.Now;
                    list.Add(user);
                    var result = await _user.AddUser(list);
                    return "User Added Successfully";
                }
                return "Failed To Add User";

            }
            else
            {
                var existing = await _user.GetUserById(user.Id);
                var existingName = await _user.GetUserByEmail(user.Email);
                if (existingName != null && existingName.Id != user.Id)
                {
                    return "User Already Exists with same Email.";
                }
                if (existing != null)
                {
                    UserDto item = new()
                    {
                        Id = existing.Id,
                        Name = user.Name ?? existing.Name,
                        RoleId = user.RoleId != 0 ? user.RoleId : existing.RoleId,
                        Address = user.Address ?? existing.Address,
                        Password = user.Password ?? existing.Password,
                        Email = user.Email ?? existing.Email,
                        ContactNo = user.ContactNo ?? existing.ContactNo,
                        IsActive = user.IsActive ?? existing.IsActive,
                        CreatedAt = existing.CreatedAt,
                        CreatedBy = existing.CreatedBy,
                        UpdatedAt = DateTime.Now,
                        UpdatedBy = user.UpdatedBy,
                    };

                    list.Add(item);
                    var result = await _user.UpdateUser(list);
                    if (result.First().IsActive == false)
                    {
                        return "User Deleted";
                    }
                    else if (result != null)
                    {
                        return "User Updated Successfully";
                    }
                    return "Failed To Update User";
                }
                return "User Not Found";
            }
        }

        public async Task<PagedResult<UserDto>> GetUser(bool status, int pageNumber, int pageSize, string search)
        {
            var result = await _user.GetUsers(x => x.IsActive == status, pageNumber, pageSize, search);
            var role = await _roleRepository.GetRoles();
            var user = from u in result.Items
                       join r in role on u.RoleId equals r.Id into rGroup
                       from r in rGroup.DefaultIfEmpty()
                       select new UserDto
                       {
                           Id = u.Id,
                           Name = u.Name,
                           RoleId = u.RoleId,
                           RoleName = r.Name,
                           Email = u.Email,
                           //  Password = u.Password,
                           Address = u.Address,
                           ContactNo = u.ContactNo,
                           IsActive = u.IsActive,
                           CreatedAt = u.CreatedAt,
                           CreatedBy = u.CreatedBy,
                           UpdatedAt = u.UpdatedAt,
                           UpdatedBy = u.UpdatedBy,
                       };
            result.Items = user;
            return result;
        }
        public async Task<UserDto> GetUserById(int id)
        {
            var user = await _user.GetUserById(id);
            var role = await _roleRepository.GetRoleById(user.RoleId);
            var result = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                RoleId = user.RoleId,
                RoleName = role.Name,
                Email = user.Email,
                Password = user.Password,
                Address = user.Address,
                ContactNo = user.ContactNo,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                CreatedBy = user.CreatedBy,
                UpdatedAt = user.UpdatedAt,
                UpdatedBy = user.UpdatedBy,
            };
            return result;
        }

        public async Task<PagedResult<UserDto>> GetUserByRole(int pageNumber, int pageSize, string search)
        {
            var list = await _user.GetUsers(x => x.IsActive == true && x.RoleId != 1, pageNumber, pageSize, search);

            var ids = list.Items
                          .Select(x => x.CreatedBy)
                          .Concat(list.Items.Select(x => x.UpdatedBy))
                          .Where(id => id.HasValue) // optional: exclude nulls if IDs are nullable
                          .Distinct()
                          .ToArray();

            var users = await _user.GetUsersByIds(ids);

            // Force projection and assign back to Items
            list.Items = list.Items.Select(x =>
            {
                x.CreatedByName = users.FirstOrDefault(u => u.Id == x.CreatedBy)?.Name;
                x.UpdatedByName = users.FirstOrDefault(u => u.Id == x.UpdatedBy)?.Name;
                return x;
            }).ToList();

            return list;
        }

        public async Task<int> AddUsers(UserDto data)
        {
            var isExist = await _user.GetUserByInfo(data);
            if (isExist.Any()) { return -1; }
            else
            {
                List<UserDto> dataList = new List<UserDto> { data };
                var result = await _user.AddUsers(dataList);
                if (result.Any())
                {
                    var userId = result.FirstOrDefault().Id;
                    var createdBy = result.FirstOrDefault().CreatedBy;
                    var roleId = result.FirstOrDefault().RoleId;
                    var permissions = await _permissionRepository.GetPermissionByRoleId(roleId);
                    if (permissions != null && permissions.Any())
                    {
                        permissions.ToList().ForEach(x => { x.Id = 0; x.UserId = result.FirstOrDefault().Id; x.CreatedAt = DateTime.Now; x.CreatedBy = createdBy; });
                        var permResult = await _permissionRepository.AddPermission(permissions);
                    }
                    else
                    {
                        var menu = await _menuRepository.GetMenu();
                        List<PermissionDto> perms = new List<PermissionDto>();
                        menu.ToList().ForEach(x =>
                        {
                            PermissionDto item = new PermissionDto();
                            item.MenuId = x.Id;
                            item.UserId = userId;
                            item.RoleId = roleId;
                            item.IsActive = true;
                            item.CreatedAt = DateTime.Now;
                            item.CreatedBy = createdBy;
                            perms.Add(item);
                        });
                        var permResult = await _permissionRepository.AddPermission(perms);
                    }
                    return result.FirstOrDefault().Id;
                }
                else
                {
                    return 0;
                }
            }
        }

        public async Task<Int32> UpdateUsers(UserDto data)
        {
            var isExist = await _user.GetUserByUserId(data.Id);
            var chk = await _user.GetUserByInfo(data);

            bool isMatch = chk.Any(x => x.Name.ToLower() == data.Name.ToLower() && x.Id != data.Id && (x.Email == data.Email && x.ContactNo == data.ContactNo));
            if (isMatch)
            {
                return -1;
            }

            if (isExist.Any())
            {
                var existingProduct = isExist.FirstOrDefault();
                if (existingProduct != null)
                {
                    data.RoleId = data.RoleId == 0 ? existingProduct.RoleId : data.RoleId;
                    data.CreatedBy = existingProduct.CreatedBy;
                    data.CreatedAt = existingProduct.CreatedAt;
                    data.UpdatedBy = data.UpdatedBy;
                    data.UpdatedAt = DateTime.Now;
                    data.IsActive = existingProduct.IsActive;
                }

                List<UserDto> updateList = new List<UserDto> { data };
                var result = await _user.UpdateUser(updateList);
                if (result.Any())
                {
                    var userId = result.FirstOrDefault().Id;
                    var roleId = result.FirstOrDefault().RoleId;
                    var updatedBy = result.FirstOrDefault().UpdatedBy;
                    var createdBy = result.FirstOrDefault()?.CreatedBy;

                    var permissions = await _permissionRepository.GetPermissionsByUser(userId);
                    var menu = await _menuRepository.GetMenu();

                    // Compare actual MenuId values instead of just count
                    var menuIds = menu.Select(x => x.Id).ToHashSet();
                    var permissionIds = permissions.Select(x => x.MenuId).Distinct().ToHashSet();

                    // Check if there are any new menus not present in permissions
                    var newMenuIds = menuIds.Except(permissionIds).ToList();

                    if (newMenuIds.Any())
                    {
                        // Get list of new menu items
                        var newMenuItems = menu.Where(x => newMenuIds.Contains(x.Id)).ToList();

                        // Create permissions for new menus
                        List<PermissionDto> newPermissions = new List<PermissionDto>();
                        newMenuItems.ForEach(x =>
                        {
                            PermissionDto item = new PermissionDto
                            {
                                MenuId = x.Id,
                                UserId = userId,
                                RoleId = roleId,
                                IsActive = true,
                                CreatedAt = DateTime.Now,
                                CreatedBy = createdBy
                            };
                            newPermissions.Add(item);
                        });

                        // Save new permissions
                        var newpermsResult = await _permissionRepository.AddPermission(newPermissions);
                    }

                    // Else: menu-permission count matches AND role is changed => update role-specific permissions
                    else if (menuIds.SetEquals(permissionIds) && data.RoleId != existingProduct.RoleId)
                    {
                        // Update RoleId for user's permissions
                        permissions.ToList().ForEach(x =>
                        {
                            x.RoleId = data.RoleId;
                        });

                        var permUpdateResult = await _permissionRepository.UpdatePermission(permissions);

                        // Get permissions of new role
                        var roleWisePerms = await _permissionRepository.GetPermissionByRoleId(data.RoleId);

                        // Sync user permissions with role-level actions
                        var updatedPermissions = from userPerm in permissions
                                                 join rolePerm in roleWisePerms on userPerm.MenuId equals rolePerm.MenuId
                                                 select new PermissionDto
                                                 {
                                                     Id = userPerm.Id,
                                                     MenuId = userPerm.MenuId,
                                                     UserId = userPerm.UserId,
                                                     RoleId = rolePerm.RoleId,
                                                     IsActive = true,
                                                     Actions = rolePerm.Actions,
                                                     UpdatedAt = DateTime.Now,
                                                     UpdatedBy = updatedBy
                                                 };

                        var updatedPermsResult = await _permissionRepository.UpdatePermission(updatedPermissions);
                    }

                    return 1;

                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return -2;
            }

        }

        public async Task<object> SyncUsersBulk()
        {
            // Step 1: Get all active users
            var allUsers = await _user.GetAllUsers();
            if (allUsers == null || !allUsers.Any())
                return new { success = false, message = "No Users Found" };

            // Step 2: Get all menus
            var allMenus = await _menuRepository.GetMenu();
            if (allMenus == null || !allMenus.Any())
                return new { success = false, message = "No Menus Found" };

            // Step 3: Get all existing permissions once
            var allUserIds = allUsers.Select(u => u.Id).ToList();
            var existingPermissions = await _permissionRepository.GetPermissions();
            // Make sure this method returns all permissions for these users

            var newPermissions = new List<PermissionDto>();

            foreach (var user in allUsers)
            {
                var userExistingMenuIds = existingPermissions
                    .Where(p => p.UserId == user.Id)
                    .Select(p => p.MenuId)
                    .ToHashSet();

                // Find menus missing for this user
                var missingMenuIds = allMenus.Select(m => m.Id).Except(userExistingMenuIds);

                foreach (var menuId in missingMenuIds)
                {
                    newPermissions.Add(new PermissionDto
                    {
                        MenuId = menuId,
                        UserId = user.Id,
                        RoleId = user.RoleId, // mandatory, set to user's current role
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        CreatedBy = user.CreatedBy
                    });
                }
            }

            // Step 4: Bulk insert missing permissions
            if (newPermissions.Any())
                await _permissionRepository.AddPermission(newPermissions);

            return new { success = true, message = "All Users Synced Successfully", addedCount = newPermissions.Count };
        }
        public async Task<long> UpdateUserbyColumn(UserDto data)
        {
            data.IsActive = false;
            List<UserDto> updatelist = new List<UserDto>() { data };
            var result = await _user.UpdateUserbyColumn(updatelist, ["IsActive", "UpdatedAt", "UpdatedBy"]);
            if (result.Any())
            {
                return result.FirstOrDefault().Id;
            }
            else
            {
                return 0;
            }
        }
    }
}
