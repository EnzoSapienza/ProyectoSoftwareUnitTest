using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IMappers;
using Domain.Entities;
using System.Security.Authentication;

namespace Application.UseCases
{
    public class BlueprintService(IBlueprintQuery query, IBlueprintCommand command, IBlueprintMapper mapper, IEventTaskCommand taskCommand, IEventTaskMapper taskMapper, IJwtService jwtService) : IBlueprintService
    {
        private readonly IBlueprintQuery _query = query;
        private readonly IBlueprintCommand _command = command;
        private readonly IBlueprintMapper _mapper = mapper;
        private readonly IEventTaskCommand _taskCommand = taskCommand;
        private readonly IEventTaskMapper _taskMapper = taskMapper;
        private readonly IJwtService _jwtService = jwtService;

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

        public async Task<IList<CreateBlueprintResponse>> CreateServiceBlueprint(List<ServiceBlueprintRequest> request)
        {
            // Extraer el rol del contexto de seguridad
            // Conocer el rol es responsabilidad de Application, no de Presentation
            var userRole = this._jwtService.GetRoleIdFromToken();

            if (userRole != 2)
                throw new ExceptionBadRequest("Sólo los administradores pueden crear blueprints.");

            // TODO: Validar que los servicios existan

            var blueprints = await this._mapper.GetAllServiceBlueprints(request);
            await this._command.AddRangeAsync(blueprints);
            return await this._mapper.GetAllCreateResponses(blueprints);
        }

        // Nota: IEnumerable<T> para evitar problemas de invariancia con IList<T>
        private async Task<List<CreateEventTaskResponse>> CreateTasksFromBlueprints(Guid organizerId, IEnumerable<TaskBlueprint> blueprints, int eventId, DateTime eventDate)
        {
            var tasks = await this._taskMapper.GetFromBlueprints(blueprints, eventId, eventDate, organizerId);
            await this._taskCommand.InsertRangeEventTasks(tasks);
            return await this._taskMapper.GetAllCreateResponses(tasks);
        }
    }
}
