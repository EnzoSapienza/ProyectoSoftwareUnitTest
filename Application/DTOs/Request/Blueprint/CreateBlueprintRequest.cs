using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Request.Blueprint
{
    public class CreateBlueprintRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public required int AssociatedResourceId { get; set; }

        [Required]
        [MinLength(1)]
        public required IEnumerable<BlueprintRequest> BlueprintsData { get; set; }

    }

    public class BlueprintRequest
    {
        [Required]
        [MinLength(1)]
        [NotWhiteSpace]
        public required string Name { get; set; }

        [MinLength(1)]
        [NotWhiteSpace]
        public string? Description { get; set; }

        [Required]
        public required int DaysBeforeEvent { get; set; }
    }
}
