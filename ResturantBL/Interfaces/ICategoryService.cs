using ResturantBL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Interfaces
{
    public interface ICategoryService
    {
        public Task<IEnumerable<CategoryDTO>> GetAll();
        public Task<CategoryDTO?> GetById(int categoryId);
        public Task CreateCategory(CategoryCreateDTO categoryDTO);
        public Task UpdateCategory(CategoryDTO categoryDTO);
        public Task DeleteCategory(int categoryId);
    }
}
