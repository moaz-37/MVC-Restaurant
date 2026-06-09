using ResturantBL.DTOs;
using ResturantDAL.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Interfaces
{
    public interface ICartService
    {
        public Task AddProductToCart(int cartId, int productId, int quantity);
        public Task RemoveProductFromCart(int cartId, int productId, bool removeOnce);
        public Task<bool> ValidateCartBeforeOrder(int cartId);
        public Task<Cart?> GetCart(string userId);
        public Task<CartDTO> GetCartDTO(string userId);
        public Task ClearCart(int cartId);
    }
}
