using LMS.BLL.Models;
using LMS.BLL.Service;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        public IActionResult Index()
        {
            var result = _userService.GetAllUsers();
            return View(result);
        }
        public async Task<IActionResult> Details(string id) 
        {
            var user = await _userService.GetById(id);
            return View(user);
        }
        public async Task<IActionResult> Update(string id) 
        {
            var user = await _userService.GetById(id);
            if (user == null)
                return NotFound();

            var model = new UpdateUserDTO
            {
                Id = user.Id,
                FullName = user.UserName, 
                Email = user.Email
            };

            return View(model);  
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateUserDTO model)
        {
            if (ModelState.IsValid) 
            {
                var result = await _userService.UpdateUser(model);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            
            return View(model);
        }
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.GetById(id);
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(ApplicationUser model)
        {
            if (ModelState.IsValid)
            {
                IdentityResult result = await _userService.DeleteUser(model);
                if(result.Succeeded)
                    return RedirectToAction("Index");
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }

            }
           
            return View(model);
        }

    }
}
