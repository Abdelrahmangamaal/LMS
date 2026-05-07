using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity = Microsoft.AspNetCore.Identity;


namespace LMS.BLL.Service
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelper _urlHelper;

        public UserManagementService(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager ,
            IHttpContextAccessor httpContextAccessor, IUrlHelperFactory urlHelperFactory)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
            var actionContext = new ActionContext(
                _httpContextAccessor.HttpContext,
                _httpContextAccessor.HttpContext.GetRouteData(),
                new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor()
            );

            _urlHelper = urlHelperFactory.GetUrlHelper(actionContext);
        }

        public async Task<IdentityResult> RegisterUser(RegistrationDTO model)
        {
            var user = new ApplicationUser()
            {
                UserName = model.FullName,
                Email = model.Email,
                IsAgree = model.IsAgree
            };
            return await _userManager.CreateAsync(user,model.Password);
        }
        public async Task<Identity.SignInResult> LoginUser(LoginDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null) 
            {
                return Identity.SignInResult.Failed;
            }
            return await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe,false);

        }

        public async Task LogOffUser()
        {
          await  _signInManager.SignOutAsync();
        }

        public async Task<bool> ForgetPasswordUser(ForgetPasswordDTO model)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null) 
                {
                    return false;
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var request = _httpContextAccessor.HttpContext.Request;

                var passwordResetLink = _urlHelper.Action(
                    "ResetPassword",
                    "Account",
                    new { Email = model.Email, Token = token },
                    request.Scheme
                );

                ExceptionLogger.Logs("Password Reset Link : " + passwordResetLink);

                return true;
            }
            catch (Exception ex)
            {
                ExceptionLogger.Logs(ex.InnerException.Message);
                return false;
            }
        }

        public async Task<IdentityResult> ResetPasswordUser(ResetPasswordDTO model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });
            }
            return await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
        }
    }
    public interface IUserManagementService
    {
        public Task<IdentityResult> RegisterUser(RegistrationDTO model);
        public Task<Identity.SignInResult> LoginUser(LoginDTO model);
        public Task LogOffUser();
        public Task<bool> ForgetPasswordUser(ForgetPasswordDTO model);
        public Task<IdentityResult> ResetPasswordUser(ResetPasswordDTO model);



    }
}
