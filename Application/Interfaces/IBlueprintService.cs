using Application.DTOs.Request;
using Application.DTOs.Response;

namespace Application.Interfaces
{
    public interface IBlueprintService
    {
        Task<IList<CreateBlueprintResponse>> CreateServiceBlueprint(List<CreateBlueprintRequest> request);

        Task<IList<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request);

        Task<IList<TaskBlueprintResponse>> GetEventBlueprints(int eventTypeId);
        
        Task<IList<TaskBlueprintResponse>> GetServiceBlueprints(int serviceIds);
    }
}
