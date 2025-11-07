using Application.DTOs.Request;
using Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IBlueprintService
    {
        Task<IList<EventTaskResponse>> CreateByService(TaskByServiceRequest request);

        Task<IList<EventTaskResponse>> CreateByEventType(TaskByTypeRequest request);
    }
}
