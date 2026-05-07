using LMS.BLL.Models;
using LMS.BLL.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LMS.Portal.Controllers
{
    [Authorize(Roles = "Admin , User")]
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        public ReservationController(
            IReservationService reservationService,
            IBookService bookService,
            IMemberService memberService)
        {
            _reservationService = reservationService;
            _bookService = bookService;
            _memberService = memberService;
        }
        public async Task<IActionResult> Index()
        {
            await _reservationService.ExpireReservations();
            var data = await _reservationService.GetAllReservations();
            return View(data);
        }
        public async Task<IActionResult> Details(int id)
        {
            var data = await _reservationService.GetReservationBy(id);
            return View(data);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true),
                "Id", "Title");
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReservationTransactionDTO model)
        {
            if (ModelState.IsValid)
            {
                bool result = await _reservationService.CreateReservation(model);
                if (result)
                    return RedirectToAction("Index");
                ModelState.AddModelError("", "Book is not available for reservation");
            }
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true),
                "Id", "Title");
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name");
            return View(model);
        }

        public async Task<IActionResult> Update(int id)
        {
            var data = await _reservationService.GetReservationBy(id);
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true || b.Id == data.BookId),
                "Id", "Title", data.BookId);
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name", data.MemberId);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ReservationTransactionDTO model)
        {
            if (ModelState.IsValid)
            {
                await _reservationService.UpdateReservation(model);
                return RedirectToAction("Index");
            }
            ViewBag.Books = new SelectList(
                (await _bookService.GetAllBooks()).Where(b => b.IsAvailable == true || b.Id == model.BookId),
                "Id", "Title", model.BookId);
            ViewBag.Members = new SelectList(await _memberService.GetAllMembers(), "Id", "Name", model.MemberId);
            return View(model);
        }
        public async Task<IActionResult> Cancel(int id)
        {
            var data = await _reservationService.GetReservationBy(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(ReservationTransactionDTO model)
        {
            bool result = await _reservationService.CancelReservation(model);
            if (result)
                return RedirectToAction("Index");
            ModelState.AddModelError("", "Something went wrong");
            return View(model);
        }
    }
}
