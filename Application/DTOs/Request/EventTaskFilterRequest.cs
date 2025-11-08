
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Request
{
    public class EventTaskFilterRequest
    {
        public int? EventId { get; set; }
        public int? BlueprintId { get; set; }
        public DateOnly? DueDateFrom { get; set; }
        public DateOnly? DueDateTo { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public bool OrderByDateAsc { get; set; } = true;
    }
}