using Application.DTOs;
using Application.DTOs.Request.Blueprint;
using Application.DTOs.Response;
using Application.DTOs.Response.EventTask;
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
        [Authorize]
        [HttpPost("Task")]
        [ProducesResponseType(typeof(IEnumerable<EventTaskResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<EventTaskResponse>>> CreateTask([FromBody] TaskByBlueprintRequest request)
        {
            var organizerId = this._jwtService.GetUserIdFromToken();
            var result = await this._service.CreateTasks(organizerId, request);
            return StatusCode(201, result);
        }


        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<TaskBlueprintResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<TaskBlueprintResponse>>> GetAllEventBlueprints([FromQuery] BlueprintType type, [FromQuery] int referenceId)
        {
            if (referenceId <= 0)
                throw new ExceptionBadRequest("El id referenciado debe ser mayor a 0.");

            switch (type)
            {
                case BlueprintType.eventType:
                    var eventBlueprints = await this._service.GetEventBlueprints(referenceId);
                    return Ok(eventBlueprints);
                case BlueprintType.service:
                    var serviceBlueprints = await this._service.GetServiceBlueprints(referenceId);
                    return Ok(serviceBlueprints);
                default:
                    throw new ExceptionBadRequest("Tipo de Blueprint inesperado");
            }
        }

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(IEnumerable<TaskBlueprintResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<TaskBlueprintResponse>>> CreateBlueprints([FromQuery] BlueprintType type, [FromBody] CreateBlueprintRequest request)
        {
            var userRole = this._jwtService.GetRoleIdFromToken();

            switch (type)
            {
                case BlueprintType.eventType:
                    var eventResult = await _service.CreateEventBlueprint(request, userRole);
                    return StatusCode(StatusCodes.Status201Created, eventResult);
                case BlueprintType.service:
                    var serviceResult = await _service.CreateServiceBlueprint(request, userRole);
                    return StatusCode(StatusCodes.Status201Created, serviceResult);
                default:
                    throw new ExceptionBadRequest("Tipo de Blueprint inesperado");
            }
        }

        [HttpPatch("{id}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateBlueprint(int id, [FromBody] UpdateBlueprintRequest request)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El Id de Blueprint es invalido");
            var userRole = this._jwtService.GetRoleIdFromToken();
            await _service.UpdateBlueprint(id, request, userRole);
            return NoContent();
        }
    }
}
