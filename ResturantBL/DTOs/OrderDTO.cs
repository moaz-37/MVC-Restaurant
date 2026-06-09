using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;

namespace ResturantBL.DTOs
{
    public record OrderDTO(int id, Status status, DateTime createdAt, decimal totalPrice, string userId, List<OrderProduct> items);
}
