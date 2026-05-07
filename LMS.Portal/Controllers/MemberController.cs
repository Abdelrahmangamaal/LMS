using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin , User")]

    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<MemberDTO> result = await _memberService.GetAllMembers();
            return View(result);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create( MemberDTO model)
        {
            if (ModelState.IsValid) 
            {
              await  _memberService.CreateMember(model);
              return RedirectToAction("Index");
            }
            return View(model);
        }
        public async Task<IActionResult> Details(int id) 
        {
           MemberDTO member = await _memberService.GetMemberBy(id);
            return View(member);
        }
        public  async Task<IActionResult> Update(int id)
        {
            MemberDTO member = await _memberService.GetMemberBy(id);
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Update(MemberDTO model)
        {
            if (ModelState.IsValid)
            {
                await _memberService.UpdateMember(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }
        public async Task<IActionResult> Delete(int id)
        {
            MemberDTO member = await _memberService.GetMemberBy(id);
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(MemberDTO model)
        {
            if (ModelState.IsValid)
            {
                await _memberService.DeleteMember(model);
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
