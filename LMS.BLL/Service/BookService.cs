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
    public class BookService : IBookService
    {
        private readonly IGenericRepository<Book> _genericRepo;
        private readonly IMapper _mapper;

        public BookService(IGenericRepository<Book> genericRepo, IMapper mapper)
        {
            _genericRepo = genericRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<BookDto>> GetAllBooks()
        {
            IEnumerable<Book> collection = await _genericRepo.GetAllAsync(
        filter: cat => cat.IsActive == true,
        includeProperties: new List<Expression<Func<Book, object>>>
        {
        b => b.Category
        }
    );
            var result = _mapper.Map<IEnumerable<BookDto>>(collection);
            return result;
        }

        public async Task<BookDto> GetBookBy(int id)
        {
            Book book = await _genericRepo.GetByAsync(
    filter: cat => cat.IsActive == true && cat.Id == id,
    includeProperties: new List<Expression<Func<Book, object>>>
    {
        b => b.Category
    }
);
            BookDto result = _mapper.Map<BookDto>(book);

            return result;
        }
        public async Task CreateBook(BookDto model)
        {
            var Book = _mapper.Map<Book>(model);
            bool result = _genericRepo.create(Book);
            if (result)
            {
                await _genericRepo.saveAsync();
            }
            return;
        }
        public async Task UpdateBook(BookDto model)
        {
            var Book = _mapper.Map<Book>(model);
            bool result = _genericRepo.update(Book);
            if (result)
            {
                await _genericRepo.saveAsync();
            }
            return;
        }

        public async Task DeleteBook(BookDto model)
        {
            var Book = _mapper.Map<Book>(model);
            bool result = _genericRepo.delete(Book);
            if (result)
            {
                await _genericRepo.saveAsync();
            }
            return;
        }

    }
    public interface IBookService
    {
        public Task<IEnumerable<BookDto>> GetAllBooks();
        public Task<BookDto> GetBookBy(int id);
        public Task CreateBook(BookDto model);
        public Task UpdateBook(BookDto model);
        public Task DeleteBook(BookDto model);
    }

}
