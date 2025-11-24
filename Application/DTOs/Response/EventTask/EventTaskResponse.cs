using Domain.Enums;

namespace Application.DTOs.Response.EventTask
{
    public class EventTaskResponse
    {
        
        public int Id { get; set; }
        
        public int EventId { get; set; }
        
        public int? BlueprintId { get; set; }
        
        public string Name { get; set; }
        
        public string? Description { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public StatusEnum Status { get; set; }
        
        public string Result { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }

        public string? GoogleTaskId { get; internal set; }
    }
}
