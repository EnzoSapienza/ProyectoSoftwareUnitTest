using System.ComponentModel.DataAnnotations;


namespace Application.DTOs.Request
{
    public class EventTaskRequest
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public DateTime DueDate { get; set; }
    }
}
