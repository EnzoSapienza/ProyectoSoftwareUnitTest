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

        public async Task<IList<CreateEventTaskResponse>> CreateByEventType(Guid organizerId, TaskByTypeRequest request)
        {
            // TODO: Validación del id del evento y del id del usuario
            var blueprints = await _query.GetBlueprintsByEventTypeId(request.EventTypeId, request.EventId);
            return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
        }

        public async Task<IList<CreateEventTaskResponse>> CreateByService(Guid organizerId, TaskByServiceRequest request)
        {
            // TODO: Validación del id del evento y del id del usuario
            var blueprints = await _query.GetBlueprintsByServiceIds(request.ServiceIds, request.EventId);
            return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
        }

        // Nota: IEnumerable<T> para evitar problemas de invariancia con IList<T>
        private async Task<List<CreateEventTaskResponse>> CreateTasksFromBlueprints(Guid organizerId, IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate)
        {
            var tasks = await this._mapper.GetFromBlueprints(blueprints, eventId, eventDate, organizerId);
            await this._taskCommand.InsertRangeEventTasks(tasks);
            return await this._mapper.GetAllCreateResponses(tasks);
        }
    }
}
