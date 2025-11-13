using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Request
{
    public class ServiceBlueprintRequest
    {
        public required int AssociatedServiceId { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required int DaysBeforeEvent { get; set; }
    }
}
