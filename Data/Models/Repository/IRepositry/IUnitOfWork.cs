// Models/Repository/IRepositry/IUnitOfWork.cs
using GymManagement.Models.Repository.IRepositry;

namespace GymManagement.Models.Repository.IRepositry
{
    public interface IUnitOfWork
    {
        IAttendanceRepository Attendance { get; }
        IMemberRepository Member { get; }
        IBookingRepository Booking { get; }
        ITrainerRepository Trainer { get; }
        IPaymentRepository Payment { get; }
        IGymClassRepository GymClass { get; }
        ISubscriptionRepository Subscription { get; }
        IAccessTypeRepository AccessType { get; }
        IExpenseCategoryRepository ExpenseCategory { get; }
        IExpenseRepository Expense { get; }

        Task SaveAsync();  // This is the async method to save changes
        void Save();       // This is the synchronous method to save changes
    }
}