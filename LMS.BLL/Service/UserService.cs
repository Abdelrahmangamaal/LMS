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
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public List<ApplicationUser> GetAllUsers()
        {
            return _userManager.Users.ToList();
        }

        public async Task<ApplicationUser> GetById(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        public async Task<IdentityResult> UpdateUser(UpdateUserDTO model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });

            user.UserName = model.FullName;
            user.Email = model.Email;

            return await _userManager.UpdateAsync(user);
        }
        public async Task<IdentityResult> DeleteUser(ApplicationUser model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found" });
            }
            return await _userManager.DeleteAsync(user);
        }


    }
    public interface IUserService
    {
        public List<ApplicationUser> GetAllUsers();
        public Task <ApplicationUser> GetById(string id);
        public Task<IdentityResult> UpdateUser(UpdateUserDTO model);   
        public Task<IdentityResult> DeleteUser(ApplicationUser model);






    }
}
