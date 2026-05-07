using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        [HttpGet("getallmembers")]
        public async Task<IActionResult> Get() 
        { 
            var data = await _memberService.GetAllMembers();
            if (data != null)
            {
                return Ok(ApiResponse<IEnumerable<MemberDTO>>.Succeded(data));
            }
            return NotFound(ApiResponse<string>.Fail("No data found"));
        }
        [HttpGet("getmemberby/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _memberService.GetMemberBy(id);
            if (data != null)
            {
                return Ok(ApiResponse<MemberDTO>.Succeded(data));
            }
            return NotFound(ApiResponse<string>.Fail("No data found"));
        }
        [HttpPost("createmember")]
        public async Task<IActionResult> Post(MemberDTO model)
        {
            if (ModelState.IsValid) {
                await _memberService.CreateMember(model);
                return Ok(ApiResponse<string>.Succeded("Data saved"));
            }
            return NotFound(ApiResponse<string>.Fail("Invalid data"));
        }
    }
}
