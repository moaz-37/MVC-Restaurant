using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ResturantDAL.Interfaces
{
    public interface IGenericRepo<T> where T : class
    {
        /*-----------------------------------------------------*/
        public Task<T?> GetByIdAsync(int id);
        public Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
        public Task<IEnumerable<T>> GetAllAsync();
        /*-----------------------------------------------------*/
        public Task AddAsync(T entity);
        public void Update(T entity);
        public void Delete(T entity);
        public Task SaveAsync();
        /*-----------------------------------------------------*/
    }
}
