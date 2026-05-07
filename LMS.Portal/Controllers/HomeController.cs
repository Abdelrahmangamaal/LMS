using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Portal.Controllers
{
    public class HomeController : Controller
    {
        [Authorize(Roles = "Admin , User")]

        public IActionResult Index()
        {
            return View();
        }
    }
}
