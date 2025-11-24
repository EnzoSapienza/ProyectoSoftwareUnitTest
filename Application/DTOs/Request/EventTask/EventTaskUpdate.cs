using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.EventTask
{
    public class EventTaskUpdate : IValidatableObject
    {
        [MinLength(1)]
        [NotWhiteSpace]
        public string? Name { get; set; }

        [MinLength(1)]
        [NotWhiteSpace]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public StatusEnum? Status { get; set; }

        [MinLength(1)]
        [NotWhiteSpace]
        public string? GoogleTaskId { get; set; }

        [MinLength(1)]
        [NotWhiteSpace]
        public string? Result { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrEmpty(Name) && string.IsNullOrEmpty(Description) && string.IsNullOrEmpty(Result)
                && !DueDate.HasValue && !Status.HasValue && string.IsNullOrEmpty(GoogleTaskId))
                yield return new ValidationResult("Al menos un parámetro debe tener valor",
                    [nameof(Name), nameof(Description), nameof(Result), nameof(DueDate), nameof(Status)]);
        }
    }
}
