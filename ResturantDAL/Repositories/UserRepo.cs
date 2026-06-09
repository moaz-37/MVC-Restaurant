using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;

namespace ResturantDAL.Repositories
{
    public class UserRepo : GenericRepo<User>
    {
        public UserRepo(AppContextDb dbContext) : base(dbContext)
        {

        }

        /*-----------------------------------------------------*/

        /*-----------------------------------------------------*/
    }
}