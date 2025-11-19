using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.EventTask
{
    public class EventTaskFilterRequest : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int? EventId { get; set; }

        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }

        [NotWhiteSpace]
        [MinLength(1)]
        public string? Name { get; set; }
        public StatusEnum? Status { get; set; }
        public bool OrderByDateAsc { get; set; } = true;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DueDateFrom > DueDateTo)
                yield return new ValidationResult("La fecha minima debe ser menor a la fecha maxima",
                    [nameof(DueDateFrom), nameof(DueDateTo)]);
        }
    }
}