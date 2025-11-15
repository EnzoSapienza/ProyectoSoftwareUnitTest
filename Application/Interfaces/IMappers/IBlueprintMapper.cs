using Application.DTOs.Request;
using Application.DTOs.Response;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IMappers
{
    public interface IBlueprintMapper
    {
        Task<List<ServiceBlueprint>> GetAllServiceBlueprints(IEnumerable<ServiceBlueprintRequest> request);
        Task<List<CreateBlueprintResponse>> GetAllCreateResponses(IEnumerable<ServiceBlueprint> blueprints);
        TaskBlueprintResponse GetTaskBlueprintResponse(EventBlueprint blueprint);
        TaskBlueprintResponse GetTaskBlueprintResponse(ServiceBlueprint blueprint);
        TaskBlueprintResponse GetTaskBlueprintResponse(TaskBlueprint blueprint);
        List<TaskBlueprintResponse> GetAllTaskBlueprintResponse(IEnumerable<TaskBlueprint> blueprints);
    }
}
