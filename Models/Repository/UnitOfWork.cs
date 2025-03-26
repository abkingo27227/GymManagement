// Models/Repository/UnitOfWork.cs
using GymManagement.Data;
using GymManagement.Models.Repository.IRepositry;
using System;
using System.Threading.Tasks;

namespace GymManagement.Models.Repository
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext _db;

        public IAttendanceRepository Attendance { get; private set; }
        public IMemberRepository Member { get; private set; }
        public IBookingRepository Booking { get; private set; }
        public ITrainerRepository Trainer { get; private set; }
        public IPaymentRepository Payment { get; private set; }
        public IGymClassRepository GymClass { get; private set; }
        public ISubscriptionRepository Subscription { get; private set; }
        public IAccessTypeRepository AccessType { get; private set; }
        public IExpenseCategoryRepository ExpenseCategory { get; private set; }
        public IExpenseRepository Expense { get; private set; }

        public UnitOfWork(ApplicationDbContext db,
                          IAttendanceRepository attendance,
                          IMemberRepository member,
                          IBookingRepository booking,
                          ITrainerRepository trainer,
                          IPaymentRepository payment,
                          IGymClassRepository gymClass,
                          IAccessTypeRepository accessType,
                          ISubscriptionRepository subscription,
                          IExpenseCategoryRepository expenseCategory,
                          IExpenseRepository expense)
        {
            _db = db;
            Attendance = attendance;
            Member = member;
            Booking = booking;
            Trainer = trainer;
            Payment = payment;
            GymClass = gymClass;
            Subscription = subscription;
            AccessType = accessType;
            ExpenseCategory = expenseCategory;
            Expense = expense;
        }

        // Save changes synchronously
        public void Save()
        {
            _db.SaveChanges();
        }

        // Save changes asynchronously
        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}