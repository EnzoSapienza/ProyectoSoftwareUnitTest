using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Request
{
    public class CreateBlueprintRequest
    {
        public required int AssociatedResourceId { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required int DaysBeforeEvent { get; set; }
    }
}
