using Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.DTOs.Request
{
    public class EventTaskRequest
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        public int BlueprintId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public DateOnly DueDate { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public string Result { get; set; }


    }
}
