using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlueprintController(IBlueprintService service, IJwtService jwtService) : ControllerBase
    {
        private readonly IBlueprintService _service = service;
        private readonly IJwtService _jwtService = jwtService;

        // Crea tareas correspondientes al eventId
        [HttpPost("Task")]
        [ProducesResponseType(typeof(IList<EventTaskResponse>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [Authorize]
        public async Task<ActionResult<IList<EventTaskResponse>>> CreateTask([FromBody] TaskByBlueprintRequest request)
        {
            var organizerId = this._jwtService.GetUserIdFromToken();
            var result = await this._service.CreateTasks(organizerId, request);
            return StatusCode(201, result);
        }

        // EventBlueprints
        // Acá va el POST("EventBlueprint")

        [HttpGet]
        [ProducesResponseType(typeof(IList<List<TaskBlueprintResponse>>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<ActionResult<List<TaskBlueprintResponse>>> GetAllEventBlueprints([FromQuery] BlueprintType type, [FromQuery] int referenceId)
        {
            switch (type)
            {
                case BlueprintType.service:
                    var eventBlueprints = await this._service.GetEventBlueprints(referenceId);
                    return Ok(eventBlueprints);
                case BlueprintType.eventType:
                    var serviceBlueprints = await this._service.GetServiceBlueprints(referenceId);
                    return Ok(serviceBlueprints);
                default:
                    throw new ExceptionBadRequest("Tipo de Blueprint inesperado");
            }
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(IList<CreateBlueprintResponse>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<ActionResult<IList<CreateBlueprintResponse>>> Create([FromQuery] BlueprintType type, [FromBody] List<CreateBlueprintRequest> request)
        {
            switch (type)
            {
                case BlueprintType.service:
                    throw new NotImplementedException();
                case BlueprintType.eventType:
                    var result = await _service.CreateServiceBlueprint(request);
                    return StatusCode(201, result);
                default:
                    throw new ExceptionBadRequest("Tipo de Blueprint inesperado");
            }
        }
    }
}
