using LMS.BLL.Models;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Service
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(RoleManager<ApplicationRole> roleManager , UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IdentityResult> CreateRole(ApplicationRole model)
        {
            return await _roleManager.CreateAsync(model);
        }

        public List<ApplicationRole> GetAllRoles()
        {
            return _roleManager.Roles.ToList();
        }
        public async Task<List<UserInRoleDTO>> GetUserInRole(string RoleId)
        {
            var role = await _roleManager.FindByIdAsync(RoleId);

            var model = new List<UserInRoleDTO>();

            foreach (var user in _userManager.Users.ToList())
            {
                var userInRole = new UserInRoleDTO()
                {
                    UserId = user.Id,
                    UserName = user.UserName
                };

                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    userInRole.IsSelected = true;
                }
                else
                {
                    userInRole.IsSelected = false;
                }

                model.Add(userInRole);
            }

            return model;
        }
        public async Task<IdentityResult> AssignUserToRole(List<UserInRoleDTO> model, string RoleId)
        {
            var role = await _roleManager.FindByIdAsync(RoleId);

            IdentityResult result = null;

            for (int i = 0; i < model.Count; i++)
            {
                var user = await _userManager.FindByIdAsync(model[i].UserId);

                if (model[i].IsSelected && !(await _userManager.IsInRoleAsync(user, role.Name)))
                {

                    result = await _userManager.AddToRoleAsync(user, role.Name);
                }

                if (!model[i].IsSelected && (await _userManager.IsInRoleAsync(user, role.Name)))
                {
                    result = await _userManager.RemoveFromRoleAsync(user, role.Name);
                }
            }

            return result;
        }

        public async Task<ApplicationRole> GetRoleById(string id)
        {
            return await _roleManager.FindByIdAsync(id);
        }

        public async Task<IdentityResult> UpdateRole(ApplicationRole model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            if (role == null)
                return IdentityResult.Failed(new IdentityError { Description = "Role not found" });

            role.Name = model.Name;
            return await _roleManager.UpdateAsync(role);

        }

        public async Task<IdentityResult> DeleteRole(ApplicationRole model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            return await _roleManager.DeleteAsync(role);
        }
    }
    public interface IRoleService
    {
        public List<ApplicationRole> GetAllRoles();
        public Task <ApplicationRole> GetRoleById(string id);
        public Task<IdentityResult> CreateRole(ApplicationRole model);
        public Task<IdentityResult>UpdateRole(ApplicationRole model);
        public Task<IdentityResult> DeleteRole(ApplicationRole model);
        public Task<List<UserInRoleDTO>> GetUserInRole(string RoleId);
        public Task<IdentityResult> AssignUserToRole(List<UserInRoleDTO> model, string RoleId);

    }
}
