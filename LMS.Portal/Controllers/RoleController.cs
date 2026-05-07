using LMS.BLL.Models;
using LMS.BLL.Service;
using LMS.DAL.Extend;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles ="Admin")]
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        public IActionResult Index()
        {
          var result =  _roleService.GetAllRoles();
            return View(result);
        }
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ApplicationRole model)
        {
            if (ModelState.IsValid)
            {
                IdentityResult result = await _roleService.CreateRole(model);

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
        public async Task<IActionResult> AddOrRemoveUsers(string RoleId)
        {
            var data = await _roleService.GetUserInRole(RoleId);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrRemoveUsers(List<UserInRoleDTO> model, string RoleId)
        {

            var result = await _roleService.AssignUserToRole(model, RoleId);

            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
            }

            return View(model);
        }
        public async Task<IActionResult> Details(string id)
        {
           var result = await _roleService.GetRoleById(id);
            return View(result);
        }
        public async Task<IActionResult> Update(string id) 
        {
            var model = await _roleService.GetRoleById(id);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ApplicationRole model)
        {
            if (ModelState.IsValid) 
            {
                var result = await _roleService.UpdateRole(model);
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
            var model = await _roleService.GetRoleById(id);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(ApplicationRole model)
        {
            if (ModelState.IsValid)
            {
                var result = await _roleService.DeleteRole(model);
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
    }
}
