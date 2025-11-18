using Application.DTOs.EvenTask.Request;
using Application.DTOs.EvenTask.Response;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Enums;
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
        [ProducesResponseType(typeof(CreateEventTaskResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventTaskResponse>> GetEventTaskById([FromRoute] int id)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El ID de la tarea debe ser positivo");
            var organizerId = this._jwtService.GetUserIdFromToken();
            var result = await _service.GetEventTaskById(id);
            return Ok(result);
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult<EventTaskResponse>> UpdateEventTask([FromRoute] int id, [FromBody] EventTaskUpdate dto)
        {
            if (id <= 0)
                throw new ExceptionBadRequest("El ID de la tarea debe ser positivo");

            var result = await _service.Update(id, dto);
            return Ok(result);
        }

        [HttpGet("filter")]
        public async Task<ActionResult<EventTaskResponse>> GetTasksWithFilters([FromQuery] EventTaskFilterRequest filters)
        {
            var userId = _jwtService.GetUserIdFromToken();
            var result = await this._service.GetTasksWithFilters(userId, filters);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<EventTaskResponse>> GetAllEventTasks([FromQuery] StatusEnum? status, [FromQuery] bool orderByDateAsc = true)
        {
            var userId = _jwtService.GetUserIdFromToken();
            var result = await this._service.GetAllTasks(userId, status, orderByDateAsc);

            return Ok(result);
        }
    }
}