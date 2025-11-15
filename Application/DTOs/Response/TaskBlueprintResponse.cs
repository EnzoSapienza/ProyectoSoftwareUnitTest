using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class TaskBlueprintResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int? AssociatedServiceId { get; set; }
        public int? AssociatedTypeId { get; set; }
        public int DaysBeforeEvent { get; internal set; }
    }
}
