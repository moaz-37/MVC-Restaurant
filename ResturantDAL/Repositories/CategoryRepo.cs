using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;

namespace ResturantDAL.Repositories
{
    public class CategoryRepo : GenericRepo<Category>,ICategoryRepo
    {
        /*-----------------------------------------------------*/
        public CategoryRepo(AppContextDb dbContext): base(dbContext) { }

        /*-----------------------------------------------------*/
    }
}