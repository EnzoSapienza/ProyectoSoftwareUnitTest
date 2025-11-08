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

        public async Task<IList<EventTaskResponse>> CreateByEventType(Guid organizerId, TaskByTypeRequest request)
        {
            var blueprints = await _query.GetBlueprintsByEventTypeId(request.EventTypeId);
            return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
        }

        public async Task<IList<EventTaskResponse>> CreateByService(Guid organizerId, TaskByServiceRequest request)
        {
            var blueprints = await _query.GetBlueprintsByServiceIds(request.ServiceIds);
            return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
        }

        // Nota: IEnumerable<T> para evitar problemas de invariancia con IList<T>
        private async Task<List<EventTaskResponse>> CreateTasksFromBlueprints(Guid organizerId, IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate)
        {
            var result = new List<EventTaskResponse>();

            var tasks = await Task.WhenAll(blueprints.Select(async b =>
            {
                var task = await this._mapper.GetFromBlueprint(b, eventId, eventDate, organizerId);
                result.Add(await _mapper.GetEventTaskResponse(task));
                return task;
            }).ToList());

            await this._taskCommand.InsertRangeEventTasks(tasks);

            return result;
        }
    }
}
