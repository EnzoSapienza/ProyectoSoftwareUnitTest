using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic; 
using System.Threading.Tasks;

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
            try
            {
                var result = await this._service.CreateEventTask(request);
                return new JsonResult(result) { StatusCode = 201 };
            }
            catch (Exception ex)
            {
                int statusCode = ex switch
                {
                    ExceptionBadRequest => 400,
                    ExceptionNotFound => 404,
                    _ => 500
                };

                var result = new ApiError { Message = ex.Message };
                return new JsonResult(result) { StatusCode = statusCode };
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventTaskById(int id)
        {
            try
            {
                var result = await this._service.GetEventTaskById(id);
                return new JsonResult(result) { StatusCode = 200 };
            }
            catch (Exception ex)
            {
                int statusCode = ex switch
                {
                    ExceptionBadRequest => 400,
                    ExceptionNotFound => 404,
                    _ => 500
                };
                var result = new ApiError { Message = ex.Message };
                return new JsonResult(result) { StatusCode = statusCode };
            }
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

        // GET con filtros y seguridad (RL: GET /api/EventTask?orderByDate&status)
        [HttpGet]
        [ProducesResponseType(typeof(List<EventTaskResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAllEventTasks(
            [FromQuery(Name = "status")] string? status,
            // Por defecto, ordenamos de forma ascendente (true) si el parámetro está vacío o no se especifica.
            [FromQuery(Name = "orderByDate")] bool orderByDateAsc = true)
        {
            try
            {
                // SIMULACIÓN DE SEGURIDAD: 
                // En un proyecto real, el [Authorize] middleware habría extraído el ID del token.
                // Simulamos el ID del organizador, que se requiere para limitar la búsqueda.
                int userId = 1;

                var result = await this._service.GetAllTasks(userId, status, orderByDateAsc);

                return Ok(result);
            }
            catch (Exception ex)
            {
                int statusCode = ex switch
                {
                    ExceptionBadRequest => 400,
                    ExceptionNotFound => 404,
                    _ => 500
                };
                var result = new ApiError { Message = ex.Message };
                return new JsonResult(result) { StatusCode = statusCode };
            }
        }
    }
}