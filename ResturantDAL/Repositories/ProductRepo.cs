using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;

namespace ResturantDAL.Repositories
{
    public class ProductRepo : GenericRepo<Product>, IProductRepo
    {
        /*-----------------------------------------------------*/
        public ProductRepo(AppContextDb dbContext) : base(dbContext)
        {

        }
        /*-----------------------------------------------------*/
        public async Task<IEnumerable<Product>> GetByCategory(int categoryId)
            => await _dbContext.Products
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        public async Task<IEnumerable<Product>> GetAllWithCategoryAsync() =>
            await _dbContext.Products
            .Include(p => p.Category)
            .ToListAsync();
        public async Task<IEnumerable<Product>> Search(string name)
            => await _dbContext.Products
                .Where(p => p.Name.Contains(name))
                .ToListAsync();
        /*-----------------------------------------------------*/
    }
}