using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskService.Controllers
{
    public class EventTaskController : Controller
    {
        private readonly IEventTaskService _service;

        public EventTaskController(IEventTaskService service)
        {
            _service = service;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EventTaskResponse>> UpdateEventTask(int id, [FromBody] EventTaskUpdate dto)
        {
            try
            {
                var result = await _service.Update(id, dto);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"An error occurred: {ex.Message}" });
            }
        }
    }
}
