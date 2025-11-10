using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class CreateBlueprintResponse
    {
        public required int Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public required int DaysBeforeEvent { get; set; }

        public int? ServiceId { get; set; }

        public int? EventTypeId { get; set; }
    }
}
