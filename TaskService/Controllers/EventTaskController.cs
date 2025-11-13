using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventTaskController : ControllerBase
    {
        private readonly IEventTaskService _service;
        private readonly IJwtService _jwt;

        public EventTaskController(IEventTaskService service, IJwtService jwt)
        {
            _service = service;
            _jwt = jwt;
        }

        [HttpPost]
        public async Task<ActionResult<CreateEventTaskResponse>> CreateEventTask([FromBody] EventTaskRequest request)
        {
            var organizerId = _jwt.GetUserIdFromToken();
            var result = await _service.CreateEventTask(organizerId, request);
            return CreatedAtAction(nameof(GetEventTaskById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EventTaskResponse>> GetEventTaskById([FromRoute] int id)
        {
            var result = await _service.GetEventTaskById(id);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EventTaskResponse>> UpdateEventTask([FromRoute] int id, [FromBody] EventTaskUpdate dto)
        {
            var result = await _service.Update(id, dto);
            return Ok(result);
        }

        [HttpGet("filter")]
        public async Task<ActionResult<EventTaskResponse>> GetTasksWithFilters([FromQuery] EventTaskFilterRequest filters)
        {
            var userId = _jwt.GetUserIdFromToken();
            var result = await this._service.GetTasksWithFilters(userId, filters);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<EventTaskResponse>> GetAllEventTasks([FromQuery] StatusEnum? status, [FromQuery] bool orderByDateAsc = true)
        {
            var userId = _jwt.GetUserIdFromToken();
            var result = await this._service.GetAllTasks(userId, status, orderByDateAsc);

            return Ok(result);
        }
    }
}