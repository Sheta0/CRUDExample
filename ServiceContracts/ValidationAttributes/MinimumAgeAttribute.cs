using System.ComponentModel.DataAnnotations;

namespace ServiceContracts.ValidationAttributes
{
    /// <summary>
    /// Validates that the date of birth represents a person who is at least the specified minimum age.
    /// </summary>
    public class MinimumAgeAttribute : ValidationAttribute
    {
        private readonly int _minimumAge;

        public MinimumAgeAttribute(int minimumAge)
        {
            _minimumAge = minimumAge;
            ErrorMessage = $"Age must be at least {_minimumAge} years";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dateOfBirth)
            {
                var today = DateTime.Today;
                var age = today.Year - dateOfBirth.Year;

                if (dateOfBirth.Date > today.AddYears(-age))
                {
                    age--;
                }

                if (age >= _minimumAge)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult(ErrorMessage ?? $"Age must be at least {_minimumAge} years");
            }

            return new ValidationResult("Invalid date format");
        }
    }
}
