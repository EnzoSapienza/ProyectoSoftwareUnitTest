using System.ComponentModel.DataAnnotations;


namespace Application.DTOs.Request.EventTask
{
    public class EventTaskRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int EventId { get; set; }

        [Required]
        [NotWhiteSpace]
        public string Name { get; set; }

        [NotWhiteSpace]
        public string? Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
    }
}
