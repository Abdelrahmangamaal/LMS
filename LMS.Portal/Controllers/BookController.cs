using LMS.BLL.Helper;
using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Threading.Tasks;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin , User")]
    public class BookController : Controller
    {
        private readonly IBookService _bookservice;
        private readonly IBookCategoryService _bookCategoryService;

        public BookController(IBookService bookservice , IBookCategoryService bookCategoryService)
        {
            _bookservice = bookservice;
            _bookCategoryService = bookCategoryService;
        }
        public async Task <IActionResult> Index()
        {
            IEnumerable<BookDto> data = await _bookservice.GetAllBooks();
            return View(data);
        }
        public async Task<IActionResult> Details(int id)
        {
           BookDto book = await _bookservice.GetBookBy(id);
            return View(book);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(BookDto model)
        {
            if (ModelState.IsValid)
            {
                string fileName = await FileUploader.UploadAsync(model.Image, "photos");
                model.ImageName = fileName;
                await _bookservice.CreateBook(model);
                return RedirectToAction("Index");
            }
            return View(model);

        }
        public async Task<IActionResult> Update(int id)
        {
            BookDto data = await _bookservice.GetBookBy(id);
            ViewBag.ListOfCategories = new SelectList(await _bookCategoryService.GetAllCategories(), "Id", "Name", data.CategoryId);

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Update(BookDto model)
        {
            if (ModelState.IsValid)
            {
                
                await _bookservice.UpdateBook(model);
                return RedirectToAction("Index");
            }
            return View(model);

        }
        public async Task<IActionResult> Delete(int id)
        {
            BookDto data = await _bookservice.GetBookBy(id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(BookDto model)
        {
            await _bookservice.DeleteBook(model);
            return RedirectToAction("Index");
        }
    }
}
