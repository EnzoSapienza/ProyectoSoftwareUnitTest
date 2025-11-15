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
    public class ServiceBlueprintController : ControllerBase
    {
        private readonly IBlueprintService _service;
        private readonly IJwtService _jwtService;

        public ServiceBlueprintController(IBlueprintService service, IJwtService jwtService)
        {
            _service = service;
            _jwtService = jwtService;
        }

        // Crear blueprints para servicios
    [Authorize]
        [HttpPost]
        public async Task<ActionResult<IList<CreateBlueprintResponse>>> Create([FromBody] List<ServiceBlueprintRequest> request)
        {
            var result = await _service.CreateServiceBlueprint(request);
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