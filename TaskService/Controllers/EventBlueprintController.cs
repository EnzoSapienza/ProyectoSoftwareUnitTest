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

        
    }
}