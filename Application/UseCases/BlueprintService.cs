using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Domain.Entities;
using System.Security.Authentication;

namespace Application.UseCases
{
    public class BlueprintService(
        IBlueprintQuery query,
        IBlueprintCommand command,
        IBlueprintMapper mapper,
        IEventTaskCommand taskCommand,
        IEventTaskMapper taskMapper,
        IJwtService jwtService,
        IEventRequest eventRequest) : IBlueprintService
    {
        private readonly IBlueprintQuery _query = query;
        private readonly IBlueprintCommand _command = command;
        private readonly IBlueprintMapper _mapper = mapper;
        private readonly IEventTaskCommand _taskCommand = taskCommand;
        private readonly IEventTaskMapper _taskMapper = taskMapper;
        private readonly IEventRequest _eventRequest = eventRequest;
        private readonly IJwtService _jwtService = jwtService;

        public async Task<IList<CreateEventTaskResponse>> CreateByEventType(Guid organizerId, TaskByTypeRequest request)
        {
            // TODO: Validación del id del evento y del id del usuario
            var blueprints = await _query.GetBlueprintsByEventTypeId(request.EventTypeId, request.EventId);
            throw new NotImplementedException();
            //return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
        }

        public async Task<IList<CreateEventTaskResponse>> CreateByService(Guid organizerId, TaskByServiceRequest request)
        {
            // TODO: Validación del id del evento y del id del usuario
            var blueprints = await _query.GetBlueprintsByServiceIds(request.ServiceIds, request.EventId);
            throw new NotImplementedException();
            //return await CreateTasksFromBlueprints(organizerId, blueprints, request.EventId, request.EventDate);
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

        public async Task<IList<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request)
        {
            var eventResponse = await this._eventRequest.GetEvent(request.EventId);

            if (eventResponse == null)
                throw new ExceptionNotFound("El evento especificado no existe.");

            if (eventResponse.OrganizerId != organizerId)
                throw new ExceptionBadRequest("El evento no le pertenece al usuario.");

            var tasks = new List<CreateEventTaskResponse>();

            if (eventResponse.Services.Count > 0)
            {
                var serviceIds = eventResponse.Services.Select(s => s.Id).ToList();
                var serviceBlueprints = await this._query.GetBlueprintsByServiceIds(serviceIds, request.EventId);
                tasks.AddRange(await CreateTasksFromBlueprints(organizerId, serviceBlueprints, eventResponse));
            }

            var typeBlueprints = await this._query.GetBlueprintsByEventTypeId(eventResponse.EventType.Id, request.EventId);
            tasks.AddRange(await CreateTasksFromBlueprints(organizerId, typeBlueprints, eventResponse));

            return tasks;
        }

        // Nota: IEnumerable<T> para evitar problemas de invariancia con IList<T>
        private async Task<List<CreateEventTaskResponse>> CreateTasksFromBlueprints(Guid organizerId, IEnumerable<TaskBlueprint> blueprints, EventResponse eventResponse)
        {
            var tasks = await this._taskMapper.GetAllTasks(blueprints, eventResponse.Id, eventResponse.EventDate, organizerId);
            await this._taskCommand.InsertRangeEventTasks(tasks);
            return await this._taskMapper.GetAllCreateResponses(tasks);
        }
    }
}
