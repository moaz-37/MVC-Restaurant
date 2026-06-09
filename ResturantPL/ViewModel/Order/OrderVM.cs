using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;

namespace ResturantPL.ViewModel.Order
{
    public record OrderVM(int id, Status status, decimal totalPrice, List<OrderProduct> items)
    {
        public bool CanBeCancelled => status == Status.Pending;
        public bool CanBeReordered => status == Status.Delivered;
    }
}

