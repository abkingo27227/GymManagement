using GymManagement.Models;
using GymManagement.Models.Repositry;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IExpenseCategoryRepository : IRepository<ExpenseCategory>
    {
        Task<IEnumerable<ExpenseCategory>> GetActiveCategoriesAsync();
        Task<ExpenseCategory> GetByIdAsync(int id, params string[] includeProperties);
        Task<IEnumerable<ExpenseCategory>> GetAllAsync();  // Already defined

        Task AddAsync(ExpenseCategory category);  // Add this line
        void Update(ExpenseCategory category);
        ExpenseCategory Get(Expression<Func<ExpenseCategory, bool>> filter);
        IEnumerable<ExpenseCategory> GetAll();
        void Add(ExpenseCategory category);
        Task<IEnumerable<ExpenseCategory>> GetAllActiveCategories();

    }

}
