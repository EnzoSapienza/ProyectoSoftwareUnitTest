using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Application.Interfaces.IMappers;
using Domain.Entities;

namespace Application.UseCases
{
    public class BlueprintService : IBlueprintService
    {
        private readonly IEventTaskCommand _taskCommand;
        private readonly IBlueprintQuery _query;
        private readonly IEventTaskMapper _mapper;

        public BlueprintService(IEventTaskCommand taskCommand, IBlueprintQuery query, IEventTaskMapper mapper)
        {
            _taskCommand = taskCommand;
            _query = query;
            _mapper = mapper;
        }

        public async Task<IList<EventTaskResponse>> CreateByEventType(TaskByTypeRequest request)
        {
            var blueprints = await _query.GetBlueprintsByEventTypeId(request.EventTypeId);
            return await CreateTasksFromBlueprints(blueprints, request.EventId, request.EventDate);
        }

        public async Task<IList<EventTaskResponse>> CreateByService(TaskByServiceRequest request)
        {
            var blueprints = await _query.GetBlueprintsByServiceIds(request.ServiceIds);
            return await CreateTasksFromBlueprints(blueprints, request.EventId, request.EventDate);
        }

        private async Task<List<EventTaskResponse>> CreateTasksFromBlueprints(IList<TaskBlueprint> blueprints, int eventId, DateTime eventDate)
        {
            var result = new List<EventTaskResponse>();

            foreach (var blueprint in blueprints)
            {
                var task = await this._mapper.GetFromBlueprint(blueprint, eventId, eventDate);
                await this._taskCommand.InsertEventTask(task);
                result.Add(await this._mapper.GetEventTaskResponse(task));
            }

            return result;
        }
    }
}
