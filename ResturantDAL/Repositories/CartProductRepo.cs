using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;

namespace ResturantDAL.Repositories
{
    public class CartProductRepo:GenericRepo<CartProduct>,ICartProductRepo
    {
        public CartProductRepo(AppContextDb dbContext) :base(dbContext)
        {

        }
    }
}
