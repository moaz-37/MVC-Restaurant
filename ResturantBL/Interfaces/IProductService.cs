using ResturantBL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Interfaces
{
    public interface IProductService
    {
        public Task<IEnumerable<ProductDTO>> GetAll(); 
        public Task<IEnumerable<ProductDTO>> GetAllWithCategory();
        public Task<ProductEditDTO?> GetProduct(int productId);
        public Task CreateProduct(ProductCreateDTO productDTO);
        public Task UpdateProduct(ProductEditDTO productDTO);
        public Task DeleteProduct(int productId);
    }
}
