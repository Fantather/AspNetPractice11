using System.ComponentModel.DataAnnotations;

namespace AspNetPractice11.Attributes
{
    public class MinCurrentDateAttribute : ValidationAttribute
    {
        public MinCurrentDateAttribute()
        {
            ErrorMessage = "Дата должна быть не раньше сегодняшнего дня";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null) return ValidationResult.Success;
            if(value is DateOnly dateValue)
            {
                if(dateValue < DateOnly.FromDateTime(DateTime.Now))
                {
                    return new ValidationResult(ErrorMessage);
                }

                return ValidationResult.Success;
            }

            return new ValidationResult("Неверный формат даты");
        }
    }
}
