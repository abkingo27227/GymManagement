//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using GymManagement.Data;
//using Microsoft.EntityFrameworkCore;

//namespace GymManagement.Services
//{
//    public class SubscriptionBackgroundService : BackgroundService
//    {
//        private readonly ILogger<SubscriptionBackgroundService> _logger;
//        private readonly IServiceProvider _services;

//        public SubscriptionBackgroundService(
//            ILogger<SubscriptionBackgroundService> logger,
//            IServiceProvider services)
//        {
//            _logger = logger;
//            _services = services;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            _logger.LogInformation("Subscription Background Service running.");

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    using (var scope = _services.CreateScope())
//                    {
//                        var dbContext = scope.ServiceProvider
//                            .GetRequiredService<ApplicationDbContext>();

//                        // Process expired subscriptions
//                        var expiredPayments = await dbContext.Payments
//                            .Where(p => p.IsExpired && !p.IsRenewal)
//                            .Include(p => p.Member)
//                            .Include(p => p.Subscription)
//                            .ToListAsync(stoppingToken);

//                        foreach (var payment in expiredPayments)
//                        {
//                            var renewal = payment.CreateRenewal();
//                            dbContext.Payments.Add(renewal);
//                            _logger.LogInformation($"Auto-renewed subscription for {payment.Member.FullName}");
//                        }

//                        await dbContext.SaveChangesAsync(stoppingToken);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error occurred processing subscriptions");
//                }

//                // Run once per day
//                await Task.Delay(TimeSpan.FromDays(1), stoppingToken);
//            }
//        }
//    }
//}