using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin , User")]
    public class BorrowTransactionController : Controller
    {
        private readonly IBorrowTransactionService _borrowService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        public BorrowTransactionController(
            IBorrowTransactionService borrowService,
            IBookService bookService,
            IMemberService memberService)
        {
            _borrowService = borrowService;
            _bookService = bookService;
            _memberService = memberService;
        }
        public async Task<IActionResult>Index()
        {
            var data = await _borrowService.GetAllBorrows();
            return View(data);
        }
        public async Task<IActionResult> Details(int id)
        {
            var data = await _borrowService.GetBorrowBy(id);
            return View(data);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Books = new SelectList( await _bookService.GetAllBooks(),"Id", "Title");
            ViewBag.Members = new SelectList( await _memberService.GetAllMembers(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(BorrowTransactionDTO model)
        {
            if (ModelState.IsValid)
            {
                bool result = await _borrowService.CreateBorrow(model);
                if (result)
                    return RedirectToAction("Index");
                ModelState.AddModelError("", "Book is not available");
            }
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true),
                "Id", "Title");
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name");
            return View(model);
        }
        public async Task<IActionResult> Update(int id)
        {
            var data = await _borrowService.GetBorrowBy(id);
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true || b.Id == data.BookId),
                "Id", "Title", data.BookId);
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name", data.MemberId);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(BorrowTransactionDTO model)
        {
            if (ModelState.IsValid)
            {
                await _borrowService.UpdateBorrow(model);
                return RedirectToAction("Index");
            }
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true || b.Id == model.BookId),
                "Id", "Title", model.BookId);
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name", model.MemberId);
            return View(model);
        }
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _borrowService.GetBorrowBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(BorrowTransactionDTO model)
        {
            await _borrowService.DeleteBorrow(model);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Return(int id)
        {
            var data = await _borrowService.GetBorrowBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Return(BorrowTransactionDTO model)
        {
            bool result = await _borrowService.ReturnBook(model.Id);
            if (result)
                return RedirectToAction("Index");
            ModelState.AddModelError("", "Something went wrong");
            return View(model);
        }
    }
}
