using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventTaskController : Controller
    {
        private readonly IEventTaskService _service;

        public EventTaskController(IEventTaskService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEventTask([FromBody] EventTaskRequest request)
        {
            var result = await this._service.CreateEventTask(request);
            return new JsonResult(result) { StatusCode = 201 };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventTaskById(int id)
        {
            var result = await this._service.GetEventTaskById(id);
            return new JsonResult(result) { StatusCode = 200 };
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<EventTaskResponse>> UpdateEventTask(int id, [FromBody] EventTaskUpdate dto)
        {

            var result = await _service.Update(id, dto);
            return Ok(result);

        }
    }
}
