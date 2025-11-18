using Application.DTOs;
using Application.DTOs.Blueprint.Request;
using Application.DTOs.Blueprint.Response;
using Domain.Entities;

namespace Application.Interfaces.IMappers
{
    public interface IBlueprintMapper
    {
        IEnumerable<ServiceBlueprint> GetAllServiceBlueprints(CreateBlueprintRequest request);
        IEnumerable<EventBlueprint> GetAllEventBlueprints(CreateBlueprintRequest request);

        IEnumerable<IdResponse> GetAllCreateResponses(IEnumerable<TaskBlueprint> blueprints);
        TaskBlueprintResponse GetTaskBlueprintResponse(TaskBlueprint blueprint);
        IEnumerable<TaskBlueprintResponse> GetAllTaskBlueprintResponse(IEnumerable<TaskBlueprint> blueprints);
        TaskBlueprint UpdateBlueprint(TaskBlueprint blueprint, UpdateBlueprintRequest request);
    }
}
