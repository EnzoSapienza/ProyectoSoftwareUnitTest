using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Blueprint
{
    public class UpdateBlueprintRequest : IValidatableObject
    {
        [MinLength(1)]
        [NotWhiteSpace]
        public string? Name { get; set; }

        [MinLength(1)]
        [NotWhiteSpace]
        public string? Description { get; set; }

        [Range(1, int.MaxValue)]
        public int? DaysBeforeEvent { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (string.IsNullOrEmpty(Name) && string.IsNullOrEmpty(Description) && !DaysBeforeEvent.HasValue)
                yield return new ValidationResult("Al menos un campo debe tener valor",
                    [nameof(Name), nameof(Description), nameof(DaysBeforeEvent)]);
        }
    }
}
