using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesEventTaskController : ControllerBase
    {
        private readonly IEventTaskService _eventTaskService;
        private readonly IJwtService _jwtService;

        public ServicesEventTaskController(IEventTaskService eventTaskService, IJwtService jwtService)
        {
            _eventTaskService = eventTaskService;
            _jwtService = jwtService;
        }

        [HttpGet("EventTaskProgress")]
        public async Task<ActionResult<decimal>> GetEventTaskProgress([FromQuery] int eventId)
        {
            var organizerId = _jwtService.GetUserIdFromToken();
            var progress = await _eventTaskService.GetTaskProgress(eventId);
            return Ok(progress);
        }
    }
}
