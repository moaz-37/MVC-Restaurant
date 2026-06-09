using ResturantDAL.Entities;

namespace ResturantBL.DTOs
{
    public record CartDTO(int Id, string UserId, List<CartProduct> CartProducts);
}
