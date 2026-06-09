using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantDAL.Repositories
{
    public class OrderRepo : GenericRepo<Order>,IOrderRepo
    {
        /*-----------------------------------------------------*/
        public OrderRepo(AppContextDb dbContext):base(dbContext) { }
        /*-----------------------------------------------------*/
        public async Task<IEnumerable<Order>> GetOrdersByStatus(Status status) =>
            await _dbContext.Orders
                .Where(o => o.Status == status)
                .ToListAsync();

        public async Task<Order?> GetOrderWithItems(int orderId) =>
            await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        public async Task<IEnumerable<Order>> GetUserOrders(string userId) =>
            await _dbContext.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderProducts)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
        public async Task<IEnumerable<Order>> GetAllOrders() =>
            await _dbContext.Orders
                .Include(o => o.OrderProducts)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();
        /*-----------------------------------------------------*/

    }
}
