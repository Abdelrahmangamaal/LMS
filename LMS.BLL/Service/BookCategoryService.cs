using AutoMapper;
using LMS.BLL.Models;
using LMS.BLL.Repository;
using LMS.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Service
{
    public class BookCategoryService : IBookCategoryService
    {
        private readonly IGenericRepository<Category> _genericRepo;
        private readonly IMapper _mapper;

        public BookCategoryService(IGenericRepository<Category> genericRepo , IMapper mapper)
        {
            _genericRepo = genericRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<CategoryDTO>> GetAllCategories()
        {
            IEnumerable<Category> collection = await _genericRepo.GetAllAsync(cat => cat.IsActive == true);
           var result =  _mapper.Map <IEnumerable<CategoryDTO>>(collection);
            return result;
        }

        public async Task<CategoryDTO> GetCategoryBy(int id)
        {
            Category category = await _genericRepo.GetByAsync(cat => cat.Id == id && cat.IsActive == true);
            var categoryDTO = _mapper.Map<CategoryDTO>(category);
            return categoryDTO;
        }

        public async Task CreateCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result =  _genericRepo.create(category);
            if(result)
            {
               await _genericRepo.saveAsync();
            }
            return;
        }
        public async Task UpdateCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result = _genericRepo.update(category);
            if (result)
            {
                await _genericRepo.saveAsync();
            }
            return;
        }

        public async Task DeleteCategory(CategoryDTO model)
        {
            var category = _mapper.Map<Category>(model);
            bool result = _genericRepo.delete(category);
            if (result)
            {
                await _genericRepo.saveAsync();
            }
            return;
        }

    }
    public interface IBookCategoryService
    {
        public Task<IEnumerable<CategoryDTO>> GetAllCategories();
        public Task<CategoryDTO> GetCategoryBy(int id);
        public Task CreateCategory(CategoryDTO model);
        public Task UpdateCategory(CategoryDTO model);
        public Task DeleteCategory(CategoryDTO model);
        

    }
}
