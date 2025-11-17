namespace Application.DTOs.Response
{
    public class CreateBlueprintResponse
    {
        public required int Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required int DaysBeforeEvent { get; set; }

        public int? ServiceId { get; set; }

        public int? EventTypeId { get; set; }
    }
}
