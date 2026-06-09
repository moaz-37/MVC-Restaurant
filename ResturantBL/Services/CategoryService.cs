using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepo;
        public CategoryService(ICategoryRepo categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }
        public async Task CreateCategory(CategoryCreateDTO categoryDTO)
        {
            var cat  = new Category
            {
                Name = categoryDTO.Name,
            };
            await _categoryRepo.AddAsync(cat);
            await _categoryRepo.SaveAsync();
        }

        public async Task DeleteCategory(int categoryId)
        {
            var catToDel = await _categoryRepo.GetByIdAsync(categoryId);
            if(catToDel != null) 
                _categoryRepo.Delete(catToDel);
            await _categoryRepo.SaveAsync();
        }

        public async Task<IEnumerable<CategoryDTO>> GetAll()
        {
            IEnumerable<Category> list = await _categoryRepo.GetAllAsync();
            List<CategoryDTO> categoryDTOs = new List<CategoryDTO>();
            foreach(var item in list)
            {
                CategoryDTO category = new CategoryDTO(item.Id, item.Name);
                categoryDTOs.Add(category);
            }
            return categoryDTOs;
        }

        public async Task<CategoryDTO?> GetById(int categoryId)
        {
            var cat= await _categoryRepo.GetByIdAsync(categoryId);
            CategoryDTO category = new CategoryDTO(cat.Id, cat.Name);
            return category;
        }

        public async Task UpdateCategory(CategoryDTO categoryDTO)
        {
            Category category = new Category()
            {
                Id=categoryDTO.Id,
                Name = categoryDTO.Name
            };
                _categoryRepo.Update(category);
            await _categoryRepo.SaveAsync();
        }
    }
}
