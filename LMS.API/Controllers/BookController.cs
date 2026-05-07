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
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController( IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpGet("getallbooks")]
        public async Task<IActionResult> Get()
        {
            var Data = await _bookService.GetAllBooks();
            if (Data != null) 
            {
                return Ok(ApiResponse<IEnumerable<BookDto>>.Succeded(Data));
            }
            else 
            {
                return NotFound(ApiResponse<string>.Fail("No Data Found"));
            }
        }
        [HttpGet("getbookbyid/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var Data = await _bookService.GetBookBy(id);
            if (Data != null)
            {
                return Ok(ApiResponse<BookDto>.Succeded(Data));
            }
            else
            {
                return NotFound(ApiResponse<string>.Fail("No Data Found"));
            }
        }
        [HttpPost("createbook")]
        public async Task<IActionResult> Post([FromBody] BookDto model)
        {
            if (ModelState.IsValid)
            {
                await _bookService.CreateBook(model);
                return Ok(ApiResponse<string>.Succeded("Data saved"));
            }
            else
            {
                return BadRequest(ApiResponse<string>.Fail("Invalid data"));
            }
        }
        [HttpPut("editbook")]
        public async Task<IActionResult> Put([FromBody] BookDto model)
        {
            if (ModelState.IsValid)
            {
                await _bookService.UpdateBook(model);
                return Ok(ApiResponse<string>.Succeded("Data updated"));
            }
            else
            {
                return NotFound(ApiResponse<string>.Fail("Invalid data"));
            }
        }
        [HttpDelete("deletebook")]
        public async Task<IActionResult> Delete([FromBody] BookDto model)
        {
            if (ModelState.IsValid)
            {
                await _bookService.DeleteBook(model);
                return Ok(ApiResponse<string>.Succeded("Data Deleted"));
            }
            else
            {
                return NotFound(ApiResponse<string>.Fail("Invalid data"));
            }
        }

    }
}
