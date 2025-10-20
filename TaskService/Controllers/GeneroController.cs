using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Template.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneroController : ControllerBase
    {
        private readonly IGeneroService _generoService;
        public GeneroController(IGeneroService generoService)
        {
            _generoService = generoService;
        }

        //[HttpPost]
        //[ProducesResponseType(typeof(GeneroResponse), 201)]
        //public async Task<IActionResult>CreateGenero(GeneroRequest request)
        //{ 
        //    var result = await _generoService.CreateGenero(request);
        //    return Ok(result);
        //}

        //[HttpPut("{id}")]
        //[ProducesResponseType(typeof(GeneroResponse), 200)]
        //public async Task<IActionResult> UpdateGenero(GeneroRequest request,int id)
        //{ 
        //    var result = await _generoService.UpdateGenero(request, id);
        //    return Ok(result);
        //}

        //[HttpGet("{id}")]
        //[ProducesResponseType(typeof(GeneroResponse),200)]
        //public async Task<IActionResult>GetGeneroById(int id)
        //{ 
        //    var result = await _generoService.GetGeneroById(id);
        //    return Ok(result);
        //}

        //[HttpGet]
        //[ProducesResponseType(typeof(List<GeneroResponse>), 200)]
        //public async Task<IActionResult> GetAllGeneros()
        //{
        //    var result = await _generoService.GetAllGeneros();
        //    return Ok(result);
        //}

        //[HttpDelete]
        //[ProducesResponseType(typeof(GeneroResponse), 200)]
        //public async Task<IActionResult> DeleteGeneroById(int id)
        //{ 
        //    var result = await _generoService.DeleteGenero(id);
        //    return Ok(result);
        //}
    }
}
