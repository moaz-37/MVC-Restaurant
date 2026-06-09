using ResturantDAL.Entities;

namespace ResturantPL.ViewModel.Cart
{
    public record CartVM(int Id, string UserId, List<CartProduct> Items);
}