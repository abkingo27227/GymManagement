using GymManagement.Models.Repository.IRepositry;
using GymManagement.Models;
using System.ComponentModel.DataAnnotations;

public class UniquePhoneNumberAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var unitOfWork = validationContext.GetService<IUnitOfWork>();
        var model = validationContext.ObjectInstance;

        if (value == null)
        {
            return ValidationResult.Success; // Phone number is optional, so null is valid
        }

        if (model is Member member)
        {
            var existingMember = unitOfWork.Member.GetFirstOrDefaultAsync(m => m.PhoneNumber == value.ToString() && m.Id != member.Id).Result;
            if (existingMember != null)
            {
                return new ValidationResult("Phone number already exists.");
            }
        }
        else if (model is Trainer trainer)
        {
            var existingTrainer = unitOfWork.Trainer.GetFirstOrDefaultAsync(t => t.PhoneNumber == value.ToString() && t.Id != trainer.Id).Result;
            if (existingTrainer != null)
            {
                return new ValidationResult("Phone number already exists.");
            }
        }

        return ValidationResult.Success;
    }
}