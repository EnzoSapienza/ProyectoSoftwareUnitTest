namespace Application.DTOs.Request
{
    public class CreateBlueprintRequest
    {
        public required int AssociatedResourceId { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required int DaysBeforeEvent { get; set; }
    }
}
