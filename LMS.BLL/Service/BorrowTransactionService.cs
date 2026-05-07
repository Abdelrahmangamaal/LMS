using AutoMapper;
using LMS.BLL.Models;
using LMS.BLL.Repository;
using LMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Service
{
    public class BorrowTransactionService : IBorrowTransactionService
    {
        private readonly IGenericRepository<BorrowTransaction> _borrowRepo;
        private readonly IGenericRepository<Book> _bookRepo;
        private readonly IGenericRepository<ReservationTransaction> _reservationRepo;
        private readonly IMapper _mapper;

        public BorrowTransactionService(
            IGenericRepository<BorrowTransaction> borrowRepo,
            IGenericRepository<Book> bookRepo,
            IGenericRepository<ReservationTransaction> reservationRepo,
            IMapper mapper)
        {
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
            _reservationRepo = reservationRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BorrowTransactionDTO>> GetAllBorrows()
        {
            var collection = await _borrowRepo.GetAllAsync(
                includeProperties: new List<Expression<Func<BorrowTransaction, object>>>
                {
                b => b.Book,
                b => b.Member
                });
            return _mapper.Map<IEnumerable<BorrowTransactionDTO>>(collection);
        }

        public async Task<BorrowTransactionDTO> GetBorrowBy(int id)
        {
            var borrow = await _borrowRepo.GetByAsync(
                filter: b => b.Id == id ,
                includeProperties: new List<Expression<Func<BorrowTransaction, object>>>
                {
                b => b.Book,
                b => b.Member
                });
            return _mapper.Map<BorrowTransactionDTO>(borrow);
        }

        public async Task<bool> CreateBorrow(BorrowTransactionDTO model)
        {
            // 1) جيب الكتاب
            var book = await _bookRepo.GetByAsync(b => b.Id == model.BookId && b.IsActive == true);
            if (book == null)
                return false;

            // 2) لو الكتاب مش متاح، شوف لو العضو ده عنده Reservation عليه
            if (!book.IsAvailable)
            {
                var existingReservation = await _reservationRepo.GetByAsync(
                    r => r.BookId == model.BookId &&
                    r.MemberId == model.MemberId &&
                    r.IsActive == true);

                if (existingReservation == null)
                    return false;
            }

            // 3) عمل الـ BorrowTransaction
            var borrow = _mapper.Map<BorrowTransaction>(model);
            bool result = _borrowRepo.create(borrow);

            if (result)
            {
                // 4) لو عنده Reservation الغيها
                var reservation = await _reservationRepo.GetByAsync(
                    r => r.BookId == model.BookId &&
                    r.MemberId == model.MemberId &&
                    r.IsActive == true);

                if (reservation != null)
                {
                    reservation.IsActive = false;
                    _reservationRepo.update(reservation);
                }

                // 5) الكتاب مش متاح
                book.IsAvailable = false;
                _bookRepo.update(book);

                await _borrowRepo.saveAsync();
            }
            return result;
        }

        public async Task UpdateBorrow(BorrowTransactionDTO model)
        {
            var borrow = _mapper.Map<BorrowTransaction>(model);
            bool result = _borrowRepo.update(borrow);
            if (result)
                await _borrowRepo.saveAsync();
        }
        public async Task<bool> DeleteBorrow(BorrowTransactionDTO model)
        {
            var borrow = _mapper.Map<BorrowTransaction>(model);
            bool result = _borrowRepo.update(borrow);
            if (result)
                await _borrowRepo.saveAsync();
            return result;
        }

        public async Task<bool> ReturnBook(int id)
        {
            // 1) جيب الـ BorrowTransaction
            var borrow = await _borrowRepo.GetByAsync(b => b.Id == id && b.IsActive == true);
            if (borrow == null)
                return false;

            // 2) سجل تاريخ الرجوع وخلي الـ Transaction مش active
            borrow.ReturnDate = DateTime.Now;
            borrow.IsActive = false;
            bool result = _borrowRepo.update(borrow);

            if (result)
            {
                // 3) الكتاب رجع متاح
                var book = await _bookRepo.GetByAsync(b => b.Id == borrow.BookId);
                if (book != null)
                {
                    book.IsAvailable = true;
                    _bookRepo.update(book);
                }
                await _borrowRepo.saveAsync();
            }
            return result;
        }
    }
    public interface IBorrowTransactionService
    {
       public Task<IEnumerable<BorrowTransactionDTO>> GetAllBorrows();
       public Task<BorrowTransactionDTO> GetBorrowBy(int id);
       public Task<bool> CreateBorrow(BorrowTransactionDTO model);
       public Task UpdateBorrow(BorrowTransactionDTO model);
       public Task<bool> DeleteBorrow(BorrowTransactionDTO model);
       public Task<bool> ReturnBook(int id);
    }
}
