using ResturantDAL.Entities;

namespace ResturantDAL.Interfaces
{
    public interface ICartRepo : IGenericRepo<Cart>
    {
        Task<Cart?> GetCartWithItems(string userId);
        Task<Cart?> GetCartWithItemsByCartId(int cartId);
        Task ClearCart(int cartId);
    }
}