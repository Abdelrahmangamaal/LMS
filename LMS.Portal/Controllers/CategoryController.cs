using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
       [Authorize(Roles = "Admin , User")]


    public class CategoryController : Controller
    {
        private readonly IBookCategoryService _bookCategoryService;

        public CategoryController(IBookCategoryService bookCategoryService)
        {
            _bookCategoryService = bookCategoryService;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryDTO> AllCategories =  await _bookCategoryService.GetAllCategories();

            return View(AllCategories);
        }
        public async Task<IActionResult> Details(int id)
        {
           CategoryDTO data = await _bookCategoryService.GetCategoryBy(id);

            return View(data);
        }
        public IActionResult Create() 
        { 
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CategoryDTO model)
        {
            if (ModelState.IsValid) 
            {
                await _bookCategoryService.CreateCategory(model);
                return RedirectToAction("Index");
            }
            return View(model);
           
        }
        public async Task<IActionResult> Update(int id)
        {
            CategoryDTO data = await _bookCategoryService.GetCategoryBy(id);

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CategoryDTO model)
        {
            if (ModelState.IsValid) 
            {
                await _bookCategoryService.UpdateCategory(model);
                return RedirectToAction("Index");
            }
            return View(model);
            
        }
        public async Task <IActionResult> Delete(int id)
        {
            CategoryDTO data = await _bookCategoryService.GetCategoryBy(id);

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(CategoryDTO model)
        {
            await _bookCategoryService.DeleteCategory(model);
            return RedirectToAction("Index");
        }

    }
}
