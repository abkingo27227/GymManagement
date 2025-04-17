//using System;
//using System.Transactions;
//using GymManagement.Models;

//public class RenewalService
//{
//    private readonly IMemberRepository _memberRepository;
//    private readonly ISubscriptionRepository _subscriptionRepository;
//    private readonly IPaymentService _paymentService;
//    private readonly ILogger _logger;

//    Constructor with dependency injection
//    public RenewalService(
//        IMemberRepository memberRepository,
//        ISubscriptionRepository subscriptionRepository,
//        IPaymentService paymentService,
//        ILogger logger)
//    {
//        _memberRepository = memberRepository;
//        _subscriptionRepository = subscriptionRepository;
//        _paymentService = paymentService;
//        _logger = logger;
//    }

//    Method to renew a subscription
//    public RenewalResult RenewSubscription(int memberId, int subscriptionId, decimal amount, string paymentMethod)
//    {
//        try
//        {
//            Step 1: Retrieve member and subscription
//            var member = _memberRepository.GetById(memberId);
//            if (member == null)
//            {
//                return new RenewalResult { Success = false, Message = "Member not found." };
//            }

//            var subscription = _subscriptionRepository.GetById(subscriptionId);
//            if (subscription == null)
//            {
//                return new RenewalResult { Success = false, Message = "Subscription not found." };
//            }

//            Step 2: Validate input
//            if (amount <= 0)
//            {
//                return new RenewalResult { Success = false, Message = "Invalid amount." };
//            }

//            if (string.IsNullOrEmpty(paymentMethod))
//            {
//                return new RenewalResult { Success = false, Message = "Payment method is required." };
//            }

//            Step 3: Process payment
//            var paymentResult = _paymentService.ProcessPayment(amount, paymentMethod);
//            if (!paymentResult.Success)
//            {
//                return new RenewalResult { Success = false, Message = paymentResult.Message };
//            }

//            Step 4: Update subscription in a transaction
//            using (var transaction = new TransactionScope())
//            {
//                try
//                {
//                    Extend the subscription expiry date
//                   var newExpiryDate = member.EndDate.AddMonths(subscription.DurationInMonths);
//                    member.EndDate = newExpiryDate;
//                    _memberRepository.Update(member);

//                    Save payment record
//                   var payment = new Payment
//                   {
//                       MemberId = memberId,
//                       SubscriptionId = subscriptionId,
//                       Amount = amount,
//                       PaymentDate = DateTime.UtcNow,
//                       PaymentMethod = paymentMethod,
//                       IsRenewal = true
//                   };
//                    _paymentService.SavePayment(payment);

//                    Commit transaction
//                    transaction.Complete();
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error updating subscription.");
//                    return new RenewalResult { Success = false, Message = "Error updating subscription." };
//                }
//            }

//            return new RenewalResult { Success = true, Message = "Renewal successful." };
//        }
//        catch (Exception ex)
//        {
//            _logger.LogError(ex, "Unexpected error during renewal.");
//            return new RenewalResult { Success = false, Message = "An unexpected error occurred." };
//        }
//    }
//}

//Result class to return success / failure and a message
//public class RenewalResult
//{
//    public bool Success { get; set; }
//    public string Message { get; set; }
//}

//Supporting classes and interfaces
//public interface IMemberRepository
//{
//    Member GetById(int id);
//    void Update(Member member);
//}

//public interface ISubscriptionRepository
//{
//    Subscription GetById(int id);
//}

//public interface IPaymentService
//{
//    PaymentResult ProcessPayment(decimal amount, string paymentMethod);
//    void SavePayment(Payment payment);
//}

//public interface ILogger
//{
//    void LogError(Exception ex, string message);
//}

//public class PaymentResult
//{
//    public bool Success { get; set; }
//    public string Message { get; set; }
//}

//public class Payment
//{
//    public int MemberId { get; set; }
//    public int SubscriptionId { get; set; }
//    public decimal Amount { get; set; }
//    public DateTime PaymentDate { get; set; }
//    public string PaymentMethod { get; set; }
//    public bool IsRenewal { get; set; }
//}

//public class Member
//{
//    public int Id { get; set; }
//    public DateTime EndDate { get; set; }
//}

//public class Subscription
//{
//    public int Id { get; set; }
//    public int DurationInMonths { get; set; }
//}
