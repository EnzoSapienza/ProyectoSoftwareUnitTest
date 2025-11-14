using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class EventResponse
    {
        public int Id { get; set; }
        public required DateTime EventDate { get; set; }
        public required Guid OrganizerId { get; set; }
        public required string Status { get; set; }
        
        public EventTypeResponse? EventType { get; set; }
    }
    public class EventTypeResponse
    {
        public int Id { get; set; }

    }
}
