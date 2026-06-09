using Microsoft.EntityFrameworkCore;
using ResturantDAL.Context;
using ResturantDAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ResturantDAL.Repositories
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        /*-----------------------------------------------------*/
        protected readonly AppContextDb _dbContext;
        public GenericRepo(AppContextDb context)
        {
            _dbContext = context;
        }        
        /*-----------------------------------------------------*/
        public async Task<T?> GetByIdAsync(int id) => await _dbContext.Set<T>().FindAsync(id);
        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate) => await _dbContext.Set<T>().FirstOrDefaultAsync(predicate);
        public async Task<IEnumerable<T>> GetAllAsync() => await _dbContext.Set<T>().ToListAsync();

        public async Task AddAsync(T entity) => await _dbContext.Set<T>().AddAsync(entity);

        public void Update(T entity) => _dbContext.Set<T>().Update(entity);

        public void Delete(T entity) => _dbContext.Set<T>().Remove(entity);

        public async Task SaveAsync() => await _dbContext.SaveChangesAsync();
        /*-----------------------------------------------------*/
    }
}
