using System.ComponentModel.DataAnnotations;
using GymManagement.Models;
using GymManagement.Models.Repository.IRepositry;
using Microsoft.Extensions.DependencyInjection;

public class UniqueEmailAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        var unitOfWork = validationContext.GetService<IUnitOfWork>();
        var model = validationContext.ObjectInstance;

        if (value == null)
        {
            return ValidationResult.Success; // Email is optional, so null is valid
        }

        if (model is Member member)
        {
            var existingMember = unitOfWork.Member.GetFirstOrDefaultAsync(m => m.Email == value.ToString() && m.Id != member.Id).Result;
            if (existingMember != null)
            {
                return new ValidationResult("Email already exists.");
            }
        }
        else if (model is Trainer trainer)
        {
            var existingTrainer = unitOfWork.Trainer.GetFirstOrDefaultAsync(t => t.Email == value.ToString() && t.Id != trainer.Id).Result;
            if (existingTrainer != null)
            {
                return new ValidationResult("Email already exists.");
            }
        }

        return ValidationResult.Success;
    }
}