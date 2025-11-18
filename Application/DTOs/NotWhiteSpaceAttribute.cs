using System.ComponentModel.DataAnnotations;

namespace Application.DTOs
{
    public class NotWhiteSpaceAttribute : ValidationAttribute
    {
        public NotWhiteSpaceAttribute()
        : base("{0} no puede estar vacío") { }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is null)
                return ValidationResult.Success;

            if (value is string v && string.IsNullOrWhiteSpace(v))
            {
                var memberName = validationContext.MemberName ?? "";
                var displayName = validationContext.DisplayName ?? memberName;

                var errorMessage = FormatErrorMessage(displayName);

                return new ValidationResult(errorMessage, [memberName]);
            }

            return ValidationResult.Success;
        }
    }
}
