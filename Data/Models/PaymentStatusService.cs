using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GymManagement.Services
{
    public class PaymentStatusService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public PaymentStatusService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                    var expiredPayments = await dbContext.Payments
                        .Where(p => p.ExpiryDate < DateTime.UtcNow && p.Status != PaymentStatus.Overdue)
                        .ToListAsync(stoppingToken);

                    foreach (var payment in expiredPayments)
                    {
                        payment.Status = PaymentStatus.Overdue;
                    }

                    await dbContext.SaveChangesAsync(stoppingToken);
                }

                // Check every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}