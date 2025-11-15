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
        Task<IList<CreateBlueprintResponse>> CreateServiceBlueprint(List<ServiceBlueprintRequest> request);

        Task<IList<CreateEventTaskResponse>> CreateByService(Guid organizerId, TaskByServiceRequest request);

        Task<IList<CreateEventTaskResponse>> CreateByEventType(Guid organizerId, TaskByTypeRequest request);

        Task<IList<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request);
    }
}
