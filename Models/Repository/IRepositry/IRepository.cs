using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace GymManagement.Models.Repositry
{
    public interface IRepository<T> where T : class
    {
        void Add(T entity);
        T Get(Expression<Func<T, bool>> filter);
        IEnumerable<T> GetAll();
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
    }
}