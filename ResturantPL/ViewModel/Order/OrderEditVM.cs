using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;

namespace ResturantPL.ViewModel.Order
{
    public record OrderEditVM(int id,Status status,DateTime createdAt, decimal totalPrice, string userId,List<OrderProduct> items);
}
