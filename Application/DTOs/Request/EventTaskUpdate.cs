using Domain.Enums;

namespace Application.DTOs.Request
{
    public class EventTaskUpdate
    {   
        public string? Name { get; set; }

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public StatusEnum? Status { get; set; }

        public string? Result { get; set; }
    }
}
