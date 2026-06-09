using ResturantBL.DTOs;
using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;

namespace ResturantBL.Interfaces
{
    public interface IOrderService
    {
        public Task PlaceOrder(int cartId);
        public Task CancelOrder(int orderId);
        public Task ChangeOrderStatus(int orderId);
        public Task<IEnumerable<OrderDTO>> GetUserOrders(string userId);
        public Task<IEnumerable<OrderDTO>> GetAllOrdersWithProducts();
        public Task<OrderDTO?> GetOrderWithProducts(int orderId);
        public Task DeleteOrder(int orderId);
        public Task UpdateOrder(OrderDTO order);
    }
}
