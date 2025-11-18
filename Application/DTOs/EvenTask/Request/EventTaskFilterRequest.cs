using Domain.Enums;

namespace Application.DTOs.EvenTask.Request
{
    public class EventTaskFilterRequest
    {
        public int? EventId { get; set; }
        public DateOnly? DueDateFrom { get; set; }
        public DateOnly? DueDateTo { get; set; }
        public string? Name { get; set; }
        public StatusEnum? Status { get; set; }
        public bool OrderByDateAsc { get; set; } = true;
    }
}