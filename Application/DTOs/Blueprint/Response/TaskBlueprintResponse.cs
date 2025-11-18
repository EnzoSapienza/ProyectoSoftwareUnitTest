namespace Application.DTOs.Blueprint.Response
{
    public class TaskBlueprintResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? AssociatedServiceId { get; set; }
        public int? AssociatedTypeId { get; set; }
        public int DaysBeforeEvent { get; set; }
    }
}
