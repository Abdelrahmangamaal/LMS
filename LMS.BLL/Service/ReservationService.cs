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
    public class ReservationService : IReservationService
    {
        private readonly IGenericRepository<ReservationTransaction> _reservationRepo;
        private readonly IGenericRepository<Book> _bookRepo;
        private readonly IMapper _mapper;

        public ReservationService(
            IGenericRepository<ReservationTransaction> reservationRepo,
            IGenericRepository<Book> bookRepo,
            IMapper mapper)
        {
            _reservationRepo = reservationRepo;
            _bookRepo = bookRepo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReservationTransactionDTO>> GetAllReservations()
        {
            var collection = await _reservationRepo.GetAllAsync(
                filter: r => r.IsActive == true,
                includeProperties: new List<Expression<Func<ReservationTransaction, object>>>
                {
                r => r.Book,
                r => r.Member
                });
            return _mapper.Map<IEnumerable<ReservationTransactionDTO>>(collection);
        }

        public async Task<ReservationTransactionDTO> GetReservationBy(int id)
        {
            var reservation = await _reservationRepo.GetByAsync(
                filter: r => r.Id == id && r.IsActive == true,
                includeProperties: new List<Expression<Func<ReservationTransaction, object>>>
                {
                r => r.Book,
                r => r.Member
                });
            return _mapper.Map<ReservationTransactionDTO>(reservation);
        }

        public async Task<bool> CreateReservation(ReservationTransactionDTO model)
        {
            // 1) جيب الكتاب
            var book = await _bookRepo.GetByAsync(b => b.Id == model.BookId && b.IsActive == true);
                
            // 2) لو مش متاح ارجع false
            if (book == null || !book.IsAvailable)
                return false;

            // 3) عمل الـ Reservation
            var reservation = _mapper.Map<ReservationTransaction>(model);
            bool result = _reservationRepo.create(reservation);

            if (result)
            {
                // 4) الكتاب بقى مش متاح
                book.IsAvailable = false;
                _bookRepo.update(book);
                await _reservationRepo.saveAsync();
            }
            return result;
        }

        public async Task UpdateReservation(ReservationTransactionDTO model)
        {
            var reservation = _mapper.Map<ReservationTransaction>(model);
            bool result = _reservationRepo.update(reservation);
            if (result)
                await _reservationRepo.saveAsync();
        }

        public async Task<bool> CancelReservation(ReservationTransactionDTO model)
        {
            // 1) جيب الـ Reservation
            var reservation = await _reservationRepo.GetByAsync(r => r.Id == model.Id && r.IsActive == true);
            if (reservation == null)
                return false;

            // 2) الغي الـ Reservation (Soft Delete)
            reservation.IsActive = false;
            bool result = _reservationRepo.update(reservation);

            if (result)
            {
                // 3) الكتاب رجع متاح
                var book = await _bookRepo.GetByAsync(b => b.Id == reservation.BookId);
                if (book != null)
                {
                    book.IsAvailable = true;
                    _bookRepo.update(book);
                }
                await _reservationRepo.saveAsync();
            }
            return result;
        }
        public async Task ExpireReservations()
        {
            // جيب كل الـ Reservations اللى IsActive وعدى عليها التاريخ
            var expiredReservations = await _reservationRepo.GetAllAsync(
                filter: r => r.IsActive == true && r.ExpirationDate < DateTime.Now);

            foreach (var reservation in expiredReservations)
            {
                // الغي الـ Reservation
                reservation.IsActive = false;
                _reservationRepo.update(reservation);

                // رجع الكتاب متاح
                var book = await _bookRepo.GetByAsync(b => b.Id == reservation.BookId);
                if (book != null)
                {
                    book.IsAvailable = true;
                    _bookRepo.update(book);
                }
            }
            await _reservationRepo.saveAsync();
        }
    }
    public interface IReservationService
    {
        public Task<IEnumerable<ReservationTransactionDTO>> GetAllReservations();
        public Task<ReservationTransactionDTO> GetReservationBy(int id);
        public Task<bool> CreateReservation(ReservationTransactionDTO model);
        public Task UpdateReservation(ReservationTransactionDTO model);
        public Task<bool> CancelReservation(ReservationTransactionDTO model);
        public Task ExpireReservations();
    }
}
