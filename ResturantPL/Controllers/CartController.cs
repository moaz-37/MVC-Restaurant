using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResturantBL.Interfaces;
using ResturantDAL.Entities;
using ResturantPL.ViewModel.Cart;
using System.Security.Claims;

namespace ResturantPL.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        public async Task<IActionResult> Index(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                ModelState.AddModelError("", "Invalid cart user.");
                return BadRequest(ModelState);
            }
            var cart = await _cartService.GetCartDTO(Id);
            var cartVM = new CartVM(cart.Id, cart.UserId, cart.CartProducts.ToList());
            return View(cartVM);
        }

        public async Task<IActionResult> RemoveFromCart(int productId)
        {
            var userId = CurrentUserId;
            if (string.IsNullOrEmpty(userId))
            {
                ModelState.AddModelError("", "User is not authenticated.");
                return Unauthorized();
            }
            var cart = await _cartService.GetCartDTO(userId);
            if (cart == null)
            {
                ModelState.AddModelError("", "Cart not found.");
                return RedirectToAction("Index", new { id = userId });
            }
            await _cartService.RemoveProductFromCart(cart.Id, productId, removeOnce: false);
            return RedirectToAction("Index", new { id = userId });
        }

        public async Task<IActionResult> RemoveOnce(int productId)
        {
            var userId = CurrentUserId;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
            var cart = await _cartService.GetCartDTO(userId);
            if (cart == null)
                return RedirectToAction("Index", new { id = userId });
            await _cartService.RemoveProductFromCart(cart.Id, productId, removeOnce: true);
            return RedirectToAction("Index", new { id = CurrentUserId });
        }

        public async Task<IActionResult> ClearCart(int cartId)
        {
            await _cartService.ClearCart(cartId);
            return RedirectToAction("Index", new { id = CurrentUserId });
        }

        public async Task<IActionResult> PlaceOrder(int cartId)
        {
            var isValid = await _cartService.ValidateCartBeforeOrder(cartId);

            return RedirectToAction("PlaceOrder", "Order", new { cartId = cartId });
        }
    }
}
