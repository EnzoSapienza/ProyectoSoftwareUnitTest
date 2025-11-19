using System.ComponentModel.DataAnnotations;


namespace Application.DTOs.Request.EventTask
{
    public class TaskByServiceRequest
    {
        [Required]
        public required IList<int> ServiceIds { get; set; }

        [Required]
        public required int EventId { get; set; }

        [Required]
        public required DateTime EventDate { get; set; }
    }
}
