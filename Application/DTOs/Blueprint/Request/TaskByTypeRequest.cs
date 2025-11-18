using System.ComponentModel.DataAnnotations;


namespace Application.DTOs.Blueprint.Request
{
    public class TaskByTypeRequest
    {
        [Required]
        public required int EventTypeId { get; set; }

        [Required]
        public required int EventId { get; set; }

        [Required]
        public required DateTime EventDate { get; set; }
    }
}
