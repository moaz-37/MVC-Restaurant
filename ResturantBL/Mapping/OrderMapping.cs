using ResturantBL.DTOs;
using ResturantDAL.Entities;

namespace ResturantBL.Mapping
{
    public static class OrderMapping
    {
        public static OrderDTO ToDTO(this Order order)
        {
            return new OrderDTO(order.Id, order.Status,order.CreatedAt, order.TotalPrice,order.UserId, order.OrderProducts.ToList() );
        }
        public static Order ToOrder(this OrderDTO order)
        {
            return new Order()
            {
                Id = order.id,
                Status = order.status,
                CreatedAt = order.createdAt,
                TotalPrice = order.totalPrice,
                UserId = order.userId,
                OrderProducts = order.items
            };
        }
    }
}
