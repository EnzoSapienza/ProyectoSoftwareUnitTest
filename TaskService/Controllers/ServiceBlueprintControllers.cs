using Application.DTOs.Request;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ServiceBlueprintController : Controller
    {
        private readonly IBlueprintService _service;
        public ServiceBlueprintController(IBlueprintService service)
        {
            _service = service;
        }


        [HttpPost("EventTask")]
        public IActionResult CreateByService([FromBody] TaskByServiceRequest request)
        {
            var result = this._service.CreateByService(request);
            return new JsonResult(result) { StatusCode = 201 };
        }
    }
}