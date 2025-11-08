using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EventBlueprintController : ControllerBase
    {
        private readonly IBlueprintService _service;
        private readonly IJwtService _jwtService;

        public EventBlueprintController(IBlueprintService service, IJwtService jwtService)
        {
            _service = service;
            _jwtService = jwtService;
        }

        // Crea tareas a partir del tipo de evento (blueprints por tipo)
        [HttpPost("Task")]
        public async Task<ActionResult<IList<EventTaskResponse>>> CreateByEventType([FromBody] TaskByTypeRequest request)
        {
            var organizerId = _jwtService.GetUserIdFromToken();
            var result = await _service.CreateByEventType(organizerId, request);
            return StatusCode(201, result);
        }
    }
}