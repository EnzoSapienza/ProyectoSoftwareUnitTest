using Application.DTOs;
using Application.DTOs.Request.Blueprint;
using Application.DTOs.Response;
using Application.DTOs.Response.EventTask;

namespace Application.Interfaces
{
    public interface IBlueprintService
    {
        Task<IEnumerable<TaskBlueprintResponse>> CreateEventBlueprint(CreateBlueprintRequest request, int userRole);
        Task<IEnumerable<TaskBlueprintResponse>> CreateServiceBlueprint(CreateBlueprintRequest request, int userRole);

        Task<IEnumerable<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request);

        Task<IEnumerable<TaskBlueprintResponse>> GetEventBlueprints(int eventTypeId);
        
        Task<IEnumerable<TaskBlueprintResponse>> GetServiceBlueprints(int serviceIds);
        Task UpdateBlueprint(int id, UpdateBlueprintRequest request, int userRole);
    }
}
