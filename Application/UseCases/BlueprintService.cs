using Application.DTOs.External;
using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.IHttpApi;
using Application.Interfaces.IMappers;
using Domain.Entities;

namespace Application.UseCases
{
    public class BlueprintService(
        IBlueprintQuery query,
        IBlueprintCommand command,
        IBlueprintMapper mapper,
        IEventTaskCommand taskCommand,
        IEventTaskMapper taskMapper,
        IJwtService jwtService,
        IEventRequest eventRequest,
        IServiceRequest serviceRequest) : IBlueprintService
    {
        private readonly IBlueprintQuery _query = query;
        private readonly IBlueprintCommand _command = command;
        private readonly IBlueprintMapper _mapper = mapper;
        private readonly IEventTaskCommand _taskCommand = taskCommand;
        private readonly IEventTaskMapper _taskMapper = taskMapper;
        private readonly IEventRequest _eventRequest = eventRequest;
        private readonly IServiceRequest _serviceRequest = serviceRequest;
        private readonly IJwtService _jwtService = jwtService;

        public async Task<IList<CreateBlueprintResponse>> CreateServiceBlueprint(List<CreateBlueprintRequest> request)
        {
            var userRole = this._jwtService.GetRoleIdFromToken();

            if (userRole != 2)
                throw new ExceptionBadRequest("Sólo los administradores pueden crear blueprints.");

            var services = this._serviceRequest.GetServices(request.Select(s => s.AssociatedResourceId).ToList());

            var blueprints = await this._mapper.GetAllServiceBlueprints(request);
            await this._command.AddRangeAsync(blueprints);
            return await this._mapper.GetAllCreateResponses(blueprints);
        }

        public async Task<IList<CreateEventTaskResponse>> CreateTasks(Guid organizerId, TaskByBlueprintRequest request)
        {
            var eventResponse = await this._eventRequest.GetEvent(request.EventId);

            if (eventResponse == null)
                throw new ExceptionNotFound("El evento especificado no se encontró.");

            if (eventResponse.OrganizerId != organizerId)
                throw new ExceptionBadRequest("El evento no le pertenece al usuario.");

            List<CreateEventTaskResponse> tasks = [];

            if (eventResponse.Contracts.Count > 0)
            {
                var serviceIds = eventResponse.Contracts.Select(s => s.ServiceId).ToList();
                var serviceBlueprints = await this._query.GetServiceBlueprints(serviceIds, request.EventId);
                tasks.AddRange(await CreateTasksFromBlueprints(organizerId, serviceBlueprints, eventResponse));
            }

            var typeBlueprints = await this._query.GetServiceBlueprints(eventResponse.EventType.Id, request.EventId);
            tasks.AddRange(await CreateTasksFromBlueprints(organizerId, typeBlueprints, eventResponse));

            return tasks;
        }

        public async Task<IList<TaskBlueprintResponse>> GetEventBlueprints(int eventTypeId)
        {
            if (eventTypeId <= 0)
                throw new ExceptionBadRequest("El ID del tipo de evento es inválido.");

            var blueprints = await this._query.GetEventBlueprints(eventTypeId);
            return this._mapper.GetAllTaskBlueprintResponse(blueprints);
        }

        public async Task<IList<TaskBlueprintResponse>> GetServiceBlueprints(int serviceIds)
        {
            if (serviceIds <= 0)
                throw new ExceptionBadRequest("El ID del tipo de servicio es inválido.");

            var blueprints = await this._query.GetServiceBlueprints(serviceIds);
            return this._mapper.GetAllTaskBlueprintResponse(blueprints);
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
