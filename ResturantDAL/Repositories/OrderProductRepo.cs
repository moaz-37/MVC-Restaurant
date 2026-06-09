using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantDAL.Repositories
{
    internal class OrderProductRepo : GenericRepo<OrderProduct>,IOrderProductRepo
    {
        public OrderProductRepo(AppContextDb dbContext) : base(dbContext)
        {

        }
    }
}
