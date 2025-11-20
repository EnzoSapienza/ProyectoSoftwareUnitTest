using Application.DTOs;
using Application.DTOs.Request.Blueprint;
using Application.DTOs.Response;
using Application.Interfaces.IMappers;
using Domain.Entities;

namespace Application.Mappers
{
    public class BlueprintMapper : IBlueprintMapper
    {
        public IEnumerable<IdResponse> GetAllCreateResponses(IEnumerable<TaskBlueprint> blueprints)
        {
            return blueprints.Select(b => new IdResponse
            {
                Id = b.Id
            });
        }

        public IEnumerable<ServiceBlueprint> GetAllServiceBlueprints(CreateBlueprintRequest request)
        {
            return request.BlueprintsData.Select(r => new ServiceBlueprint
            {
                Name = r.Name,
                Description = r.Description,
                DaysBeforeEvent = r.DaysBeforeEvent,
                AssociatedServiceId = request.AssociatedResourceId,
            }).ToList();
        }
        public IEnumerable<EventBlueprint> GetAllEventBlueprints(CreateBlueprintRequest request)
        {
            return request.BlueprintsData.Select(r => new EventBlueprint
            {
                Name = r.Name,
                Description = r.Description,
                DaysBeforeEvent = r.DaysBeforeEvent,
                AssociatedTypeId = request.AssociatedResourceId,
            }).ToList();
        }

        private TaskBlueprintResponse GetTaskBlueprintResponse(EventBlueprint blueprint)
        {
            return new TaskBlueprintResponse
            {
                Id = blueprint.Id,
                Name = blueprint.Name,
                Description = blueprint.Description,
                AssociatedTypeId = blueprint.AssociatedTypeId,
                DaysBeforeEvent = blueprint.DaysBeforeEvent
            };
        }

        private TaskBlueprintResponse GetTaskBlueprintResponse(ServiceBlueprint blueprint)
        {
            return new TaskBlueprintResponse
            {
                Id = blueprint.Id,
                Name = blueprint.Name,
                Description = blueprint.Description,
                AssociatedServiceId = blueprint.AssociatedServiceId,
                DaysBeforeEvent = blueprint.DaysBeforeEvent
            };
        }

        public TaskBlueprintResponse GetTaskBlueprintResponse(TaskBlueprint blueprint)
        {
            return GetTaskBlueprintResponse((dynamic)blueprint);
        }

        public IEnumerable<TaskBlueprintResponse> GetAllTaskBlueprintResponse(IEnumerable<TaskBlueprint> blueprints)
        {
            return blueprints.Select(GetTaskBlueprintResponse);
        }

        public TaskBlueprint UpdateBlueprint(TaskBlueprint blueprint, UpdateBlueprintRequest request)
        {
            blueprint.Name = request.Name ?? blueprint.Name;
            blueprint.Description = request.Description ?? blueprint.Description;
            blueprint.DaysBeforeEvent = request.DaysBeforeEvent ?? blueprint.DaysBeforeEvent;

            return blueprint;
        }
    }
}
