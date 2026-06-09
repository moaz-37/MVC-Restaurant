using ResturantBL.DTOs;
using ResturantDAL.Entities;
using ResturantPL.ViewModel.Order;

namespace ResturantPL.Mapping
{
    public static class OrderVmMapping
    {
        public static OrderVM ToVM(this OrderDTO order)
        {
            return new OrderVM(order.id,order.status,order.totalPrice,order.items);
        }
    }
}
