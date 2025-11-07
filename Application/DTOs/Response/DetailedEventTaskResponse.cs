using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Response
{
    public class DetailedEventTaskResponse : EventTaskResponse
    {
        public TaskBlueprintResponse? Blueprint { get; set; }
        public IList<TaskReferenceResponse>? TaskReferences { get; set; }
    }
}
