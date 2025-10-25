using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class EventTaskResponse
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int BlueprintId { get; set; }
        public string Name { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public bool IsGeneric { get; set; }
        public string Priority { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
