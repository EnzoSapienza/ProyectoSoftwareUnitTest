using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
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

        [HttpGet]
        [ProducesResponseType(typeof(IList<EventTaskResponse>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<ActionResult<List<TaskBlueprintResponse>>> GetBlueprints([FromBody] List<GetServiceBlueprintRequest> request)
        {
            var result = await this._service.GetServiceBlueprints(request);
            return Ok(result);
        }
    }
}
