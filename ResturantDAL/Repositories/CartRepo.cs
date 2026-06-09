using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantDAL.Repositories
{
    public class CartRepo : GenericRepo<Cart>, ICartRepo
    {
        public CartRepo(AppContextDb dbContext) : base(dbContext)
        {

        }

        public async Task ClearCart(int cartId) =>
            await _dbContext.Set<CartProduct>()
                    .Where(cp => cp.CartId == cartId)
                    .ExecuteDeleteAsync();
        public async Task<Cart?> GetCartWithItems(string userId) =>
            await _dbContext.Carts
                .Include(o => o.CartProducts)
                .ThenInclude(cp => cp.Product)
                .ThenInclude(cp => cp.Category)
                .FirstOrDefaultAsync(o => o.UserId == userId);
        public async Task<Cart?> GetCartWithItemsByCartId(int cartId) =>
            await _dbContext.Carts
                .Include(o => o.CartProducts)
                .ThenInclude(cp => cp.Product)
                .FirstOrDefaultAsync(o => o.Id == cartId);

    }
}
