using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;

namespace ResturantDAL.Interfaces
{
    public interface IOrderRepo:IGenericRepo<Order>
    {
        Task<Order?> GetOrderWithItems(int orderId);
        Task<IEnumerable<Order>> GetUserOrders(string userId);
        Task<IEnumerable<Order>> GetAllOrders();
        Task<IEnumerable<Order>> GetOrdersByStatus(Status status);
    }
}