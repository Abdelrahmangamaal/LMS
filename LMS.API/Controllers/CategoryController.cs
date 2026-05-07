using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IBookCategoryService _bookCategoryService;

        public CategoryController(IBookCategoryService bookCategoryService)
        {
            _bookCategoryService = bookCategoryService;
        }
        [HttpGet("getallcategories")]
        public async Task<IActionResult> Get()
        {
             var data = await _bookCategoryService.GetAllCategories();
            if (data != null)
            {
                return Ok(ApiResponse<IEnumerable<CategoryDTO>>.Succeded(data));
            }
            else 
            {
                return NotFound(ApiResponse<string>.Fail("No data found"));
            }
        }
        [HttpGet("getcategorybyid/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var data = await _bookCategoryService.GetCategoryBy(id);
            if (data != null)
            {
                return Ok(ApiResponse<CategoryDTO>.Succeded(data));
            }
            else
            {
                return NotFound(ApiResponse<string>.Fail("No data found"));
            }
        }
        [HttpPost("createcategory")]
        public async Task<IActionResult> post([FromBody] CategoryDTO model)
        {
            if (ModelState.IsValid)
            {
                await _bookCategoryService.CreateCategory(model);
                return Ok(ApiResponse<string>.Succeded("Data saved"));
            }
            return BadRequest(ApiResponse<string>.Fail("Invalid data"));
        }
        [HttpPut("updatecategory")]
        public async Task<IActionResult> put([FromBody] CategoryDTO model)
        {
            if (ModelState.IsValid)
            {
                await _bookCategoryService.UpdateCategory(model);
                return Ok(ApiResponse<string>.Succeded("Data updated"));
            }
            return BadRequest(ApiResponse<string>.Fail("Invalid data"));
        }
        [HttpDelete("deletecategory")]
        public async Task<IActionResult> Delete(CategoryDTO model)
        {
            if (ModelState.IsValid) 
            {
               await _bookCategoryService.DeleteCategory(model);
                return Ok(ApiResponse<string>.Succeded("Data deleted"));
            }
            return BadRequest(ApiResponse<string>.Fail("Invalid data"));
            
        }
    }
}
