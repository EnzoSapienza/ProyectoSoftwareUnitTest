using Application.DTOs.Request;
using Application.DTOs.Response;
using Application.Exceptions;
using Application.Interfaces;
using Application.UseCases;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Template.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtistaController : ControllerBase
    {
        private readonly IArtistaService _artistaService;
        public ArtistaController(IArtistaService artistaService)
        {
            _artistaService = artistaService;
        }

        //[HttpPost]
        //[ProducesResponseType(typeof(ArtistaResponse), 201)]
        //public async Task<IActionResult> CreateArtista(ArtistaRequest request)
        //{
        //    var result = await _artistaService.CreateArtista(request);
        //    return Ok(result);
        //}

        //[HttpPut("{id}")]
        //[ProducesResponseType(typeof(ArtistaResponse), 200)]
        //public async Task<IActionResult> UpdateArtista(ArtistaRequest request, int id)
        //{
        //    var result = await _artistaService.UpdateArtista(request, id);
        //    return Ok(result); 
        //}

        //[HttpGet("{id}")]
        //[ProducesResponseType(typeof(ArtistaResponse), 200)]
        //public async Task<IActionResult> GetArtistaById(int id)
        //{
        //    var result = await _artistaService.GetArtistaById(id);
        //    return Ok(result);
        //}

        //[HttpGet]
        //[ProducesResponseType(typeof(List<ArtistaResponse>), 200)]
        //public async Task<IActionResult> GetAllGeneros()
        //{
        //    var result = await _artistaService.GetAllArtistas();
        //    return Ok(result);
        //}

        //[HttpDelete]
        //[ProducesResponseType(typeof(ArtistaResponse), 200)]
        //public async Task<IActionResult> DeleteGeneroById(int id)
        //{
        //    var result = await _artistaService.DeleteArtista(id);
        //    return Ok(result);
        //}
    }
}
