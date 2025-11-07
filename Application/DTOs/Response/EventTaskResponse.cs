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
        public DateOnly? DueDate { get; set; }
        public string Status { get; set; }
        public string Result { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        //Campos extra para que el DTO muestr toda la info
        public TaskBlueprintResponse? Blueprint { get; set; }
        public IList<TaskReferenceResponse>? TaskReferences { get; set; }
    }
}
