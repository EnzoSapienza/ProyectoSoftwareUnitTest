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
    public class AlbumController : ControllerBase
    {
        private IAlbumService _albumService;
        public AlbumController(IAlbumService albumService)
        {
            _albumService = albumService;
        }

        //[HttpPost]
        //[ProducesResponseType(typeof(AlbumResponse), 201)]
        //[ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
        //[ProducesResponseType(typeof(ApiError), StatusCodes.Status409Conflict)]
        //public async Task<IActionResult> CreateAlbum(AlbumRequest request)
        //{
        //    var result = await _albumService.CreateAlbum(request);
        //    return new JsonResult(result) { StatusCode = 201 };
        //}
        //[HttpPut("{id}")]
        //[ProducesResponseType(typeof(AlbumResponse), 200)]
        //public async Task<IActionResult> UpdateAlbum(AlbumRequest request, int id)
        //{

        //    var result = await _albumService.UpdateAlbum(request, id);
        //    return Ok(result);
        //}

        //[HttpGet("{id}")]
        //[ProducesResponseType(typeof(AlbumResponse), 200)]
        //public async Task<IActionResult> GetAlbumById(int id)
        //{
        //    var result = await _albumService.GetAlbumById(id);
        //    return Ok(result);
        //}

        //[HttpGet]
        //[ProducesResponseType(typeof(List<AlbumResponse>), 200)]
        //public async Task<IActionResult> GetAllGeneros()
        //{
        //    var result = await _albumService.GetAllAlbums();
        //    return Ok(result);
        //}

        //[HttpDelete]
        //[ProducesResponseType(typeof(ArtistaResponse), 200)]
        //public async Task<IActionResult> DeleteGeneroById(int id)
        //{

        //    var result = await _albumService.DeleteAlbum(id);
        //    return Ok(result);
        //}

    }
}
