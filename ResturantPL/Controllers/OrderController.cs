using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantPL.Mapping;
using ResturantPL.ViewModel.Order;
using System.Security.Claims;

namespace ResturantPL.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            IEnumerable<OrderDTO> orderDTOs = await _orderService.GetAllOrdersWithProducts();
            List<OrderVM> orders = orderDTOs.Select(o => new OrderVM(o.id, o.status, o.totalPrice, o.items)).ToList();
            return View(orders);
        }
        [Authorize(Roles = "Kitchen")]
        public async Task<IActionResult> KitchenOrders()
        {
            IEnumerable<OrderDTO> orderDTOs = await _orderService.GetAllOrdersWithProducts();
            List<OrderVM> orders = orderDTOs.Select(o => new OrderVM(o.id, o.status, o.totalPrice, o.items)).ToList();
            return View(orders);
        }
        [Authorize(Roles = "User")]
        public async Task<IActionResult> MyOrders(string Id)
        {
            if (string.IsNullOrEmpty(Id))
            {
                TempData["Error"] = "Invalid user.";
                return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
            }
            IEnumerable<OrderDTO> list = await _orderService.GetUserOrders(Id);
            return View(list.Select(o => o.ToVM()).ToList());
        }
        [Authorize(Roles = "Admin,Kitchen")]
        public async Task<IActionResult> ChangeOrderStatus(int orderId)
        {
            if (orderId <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(KitchenOrders));
            }
            await _orderService.ChangeOrderStatus(orderId);
            return RedirectToAction(nameof(KitchenOrders));
        }
        [Authorize(Roles = "User")]
        public async Task<IActionResult> PlaceOrder(int cartId)
        {
            if (cartId <= 0)
            {
                TempData["Error"] = "Invalid cart ID.";
                return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
            }
            await _orderService.PlaceOrder(cartId);
            return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            if (orderId <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
            }
            await _orderService.CancelOrder(orderId);
            return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
        }
        [Authorize(Roles = "User")]
        public async Task<IActionResult> ReorderOrder(int orderId)
        {
            if (orderId <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
            }
            await _orderService.ChangeOrderStatus(orderId);
            return RedirectToAction(nameof(MyOrders), new { Id = CurrentUserId });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int Id)
        {
            if (Id <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(Index));
            }
            return View(Id);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOrder(int Id)
        {
            if (Id <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(Index));
            }
            await _orderService.DeleteOrder(Id);
            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int Id)
        {
            if (Id <= 0)
            {
                TempData["Error"] = "Invalid order ID.";
                return RedirectToAction(nameof(Index));
            }
            OrderDTO? dto = await _orderService.GetOrderWithProducts(Id);
            if (dto == null)
            {
                TempData["Error"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }
            OrderEditVM order = new OrderEditVM(dto.id, dto.status, dto.createdAt, dto.totalPrice, dto.userId, dto.items);
            return View(order);
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditOrder(int Id, OrderEditVM vm)
        {
            if (!ModelState.IsValid)
                return View("Edit", vm);
            OrderDTO order= new OrderDTO(vm.id,vm.status,vm.createdAt,vm.totalPrice,vm.userId,vm.items);
            await _orderService.UpdateOrder(order);
            return RedirectToAction(nameof(Index));
        }
    }
}
