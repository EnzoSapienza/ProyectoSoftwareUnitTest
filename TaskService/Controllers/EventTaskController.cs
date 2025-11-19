using Application.DTOs.Request.EventTask;
using Application.DTOs.Response.EventTask;
using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventTaskController(IEventTaskService service, IJwtService jwt) : ControllerBase
    {
        private readonly IEventTaskService _service = service;
        private readonly IJwtService _jwtService = jwt;

        [HttpPost]
        [ProducesResponseType(typeof(CreateEventTaskResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CreateEventTaskResponse>> CreateEventTask([FromBody] EventTaskRequest request)
        {
            var organizerId = _jwtService.GetUserIdFromToken();
            var result = await _service.CreateEventTask(organizerId, request);
            return CreatedAtAction(nameof(GetEventTaskById), new { id = result.Id }, result);
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DetailedEventTaskResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DetailedEventTaskResponse>> GetEventTaskById([FromRoute] int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El ID de la tarea debe ser positivo");
            var organizerId = this._jwtService.GetUserIdFromToken();
            var result = await _service.GetEventTaskById(id, organizerId);
            return Ok(result);
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(EventTaskResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventTaskResponse>> UpdateEventTask([FromRoute] int id, [FromBody] EventTaskUpdate dto)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El ID de la tarea debe ser positivo");

            var result = await _service.Update(id, dto);
            return Ok(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(EventTaskResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventTaskResponse>> GetTasksWithFilters([FromQuery] EventTaskFilterRequest filters)
        {
            var organizerRole = _jwtService.GetRoleIdFromToken();
            var userId = _jwtService.GetUserIdFromToken();
            var result = await this._service.GetAllTasks(userId, filters, organizerRole);

            return Ok(result);
        }
    }
}