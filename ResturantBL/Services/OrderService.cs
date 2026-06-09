using ResturantBL.DTOs;
using ResturantBL.Interfaces;
using ResturantBL.Mapping;
using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;
using ResturantDAL.Interfaces;
using ResturantDAL.Repositories;

namespace ResturantBL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICartRepo _cartRepo;

        public OrderService(IOrderRepo orderRepo, ICartRepo cartRepo)
        {
            _orderRepo = orderRepo;
            _cartRepo = cartRepo;
        }

        public async Task CancelOrder(int orderId)
        {
            var order = await _orderRepo.GetOrderWithItems(orderId);

            if (order == null)
                throw new Exception("Order not found");

            if (order.Status == Status.Delivered)
                throw new InvalidOperationException("Cannot cancel a delivered order.");

            if (order.Status == Status.Cancelled)
                throw new InvalidOperationException("Order is already cancelled.");

            order.Status = Status.Cancelled;

            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
        }

        public async Task ChangeOrderStatus(int orderId)
        {
            var order = await _orderRepo.GetOrderWithItems(orderId);

            if (order == null)
                throw new Exception("Order not found");

            Status newStatus = order.Status switch
            {
                Status.Pending => Status.Preparing,
                Status.Preparing => Status.Ready,
                Status.Ready => Status.Delivered,
                Status.Delivered => Status.Pending,
                Status.Cancelled => throw new InvalidOperationException("Order is cancelled"),
                _ => throw new InvalidOperationException("Invalid status")
            };

            order.Status = newStatus;

            _orderRepo.Update(order);
            await _orderRepo.SaveAsync();
        }

        public async Task PlaceOrder(int cartId)
        {
            Cart? cart = await _cartRepo.GetCartWithItemsByCartId(cartId);
            if (cart == null) throw new NullReferenceException(nameof(cart));
            var orderProducts = new List<OrderProduct>();
            decimal totalprice = 0;

            foreach (var item in cart.CartProducts)
            {
                totalprice += (item.Product.Price * item.Quantity);
                orderProducts.Add(item.ToOrderProduct());
            }

            var newOrder = new Order()
            {
                Status = Status.Pending,
                CreatedAt = DateTime.Now,
                TotalPrice = totalprice,
                UserId = cart.UserId,
                OrderProducts = orderProducts
            };

            await _orderRepo.AddAsync(newOrder);
            await _orderRepo.SaveAsync();
            await _cartRepo.ClearCart(cartId);
        }

        public async Task<IEnumerable<OrderDTO>> GetUserOrders(string userId)
        {
            IEnumerable<Order> list = await _orderRepo.GetUserOrders(userId);
            List<OrderDTO> orderDTOs = new List<OrderDTO>();
            foreach (var item in list)
            {
                orderDTOs.Add(item.ToDTO());
            }
            return orderDTOs;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllOrdersWithProducts()
        {
            IEnumerable<Order> orders = await _orderRepo.GetAllOrders();
            List<OrderDTO> orderDTOs = new List<OrderDTO>();
            foreach (var order in orders)
            {
                OrderDTO orderDTO = new OrderDTO(order.Id,order.Status,order.CreatedAt,order.TotalPrice, order.UserId, order.OrderProducts.ToList());
                orderDTOs.Add(orderDTO);
            }
            return orderDTOs;
        }

        public async Task DeleteOrder(int orderId)
        {
            Order? order = await _orderRepo.GetByIdAsync(orderId);
            if(order == null) return;
            _orderRepo.Delete(order);
            await _orderRepo.SaveAsync();
        }

        public async Task UpdateOrder(OrderDTO orderDTO)
        {
            Order order = new Order()
            {
                Id = orderDTO.id,
                Status = orderDTO.status,
                OrderProducts = orderDTO.items,
                TotalPrice = orderDTO.totalPrice,
                UserId = orderDTO.userId,
            };
        }

        public async Task<OrderDTO?> GetOrderWithProducts(int orderId)
        {
            Order? order = await _orderRepo.GetOrderWithItems(orderId);
            if (order == null) throw new NullReferenceException(nameof(order));
            OrderDTO orderDTO = new OrderDTO(order.Id, order.Status, order.CreatedAt, order.TotalPrice, order.UserId, order.OrderProducts.ToList());
            return orderDTO;
        }
    }
}
