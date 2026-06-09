using Microsoft.EntityFrameworkCore;
using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantBL.Mapping;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.Services
{
    public class CartService : ICartService
    {
        /*-----------------------------------------------------*/
        private readonly ICartRepo _cartRepo;
        private readonly ICartProductRepo _cartProductRepo;
        public CartService(ICartRepo cartRepo,ICartProductRepo cartProductRepo)
        {
            _cartRepo = cartRepo;
            _cartProductRepo = cartProductRepo;
        }
        /*-----------------------------------------------------*/
        public async Task AddProductToCart(int cartId, int productId, int quantity)
        {
            var existingItem = await _cartProductRepo.GetAsync(cp => cp.CartId == cartId && cp.ProductId == productId);

            if (existingItem != null)
                existingItem.Quantity += quantity;

            else
            {
                await _cartProductRepo.AddAsync(new CartProduct
                {
                    CartId = cartId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }
            await _cartProductRepo.SaveAsync();
        }

        public async Task<Cart?> GetCart(string userId)
        {
            return await _cartRepo.GetCartWithItems(userId);
        }
        public async Task<Cart?> GetCartByCartId(int cartId)
        {
            return await _cartRepo.GetCartWithItemsByCartId(cartId);
        }
        public async Task<CartDTO> GetCartDTO(string userId)
        {
            Cart? cart = await _cartRepo.GetCartWithItems(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                await _cartRepo.AddAsync(cart);
                await _cartRepo.SaveAsync(); 
            }
            return cart.ToDTO();
        }
        public async Task ClearCart(int cartId)
        {
            await _cartRepo.ClearCart(cartId);
        }
        public async Task RemoveProductFromCart(int cartId, int productId, bool removeOnce)
        {
            var cartProduct = await _cartProductRepo.GetAsync(cp => cp.CartId == cartId && cp.ProductId == productId);
            if (cartProduct != null)
            {
                if (removeOnce && cartProduct.Quantity > 1)
                {
                    cartProduct.Quantity--;
                }
                else
                    _cartProductRepo.Delete(cartProduct);
                await _cartProductRepo.SaveAsync();
            }
        }

        public async Task<bool> ValidateCartBeforeOrder(int cartId)
        {
            Cart? cart = await _cartRepo.GetCartWithItemsByCartId(cartId);
            if (cart == null || cart.CartProducts == null || !cart.CartProducts.Any())
                return false;
            return true;
        }
        
        /*-----------------------------------------------------*/
    }
}
