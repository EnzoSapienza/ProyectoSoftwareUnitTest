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
    public class ServiceBlueprintController : ControllerBase
    {
        private readonly IBlueprintService _service;
        private readonly IJwtService _jwtService;

        public ServiceBlueprintController(IBlueprintService service, IJwtService jwtService)
        {
            _service = service;
            _jwtService = jwtService;
        }

        // Crea tareas a partir de blueprints asociados a servicios
        [HttpPost("EventTask")]
        public async Task<ActionResult<IList<EventTaskResponse>>> CreateByService([FromBody] TaskByServiceRequest request)
        {
            var organizerId = _jwtService.GetUserIdFromToken();
            var result = await _service.CreateByService(organizerId, request);
            return StatusCode(201, result);
        }

        // Crea tareas a partir del tipo de evento (blueprints por tipo)
        [HttpPost("EventTaskByEventType")]
        public async Task<ActionResult<IList<EventTaskResponse>>> CreateByEventType([FromBody] TaskByTypeRequest request)
        {
            var organizerId = _jwtService.GetUserIdFromToken();
            var result = await _service.CreateByEventType(organizerId, request);
            return StatusCode(201, result);
        }
    }
}