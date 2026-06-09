using ResturantBL.DTOs;
using ResturantDAL.Entities;

namespace ResturantBL.Mapping
{
    public static class CartMapping
    {
        public static CartDTO ToDTO(this Cart cart)
        {
            return new CartDTO(cart.Id, cart.UserId, cart.CartProducts.ToList());
        }
    }
}
