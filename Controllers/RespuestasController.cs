using Microsoft.AspNetCore.Mvc;
using Parcial.Interfaces;
using Parcial.Models;
using Parcial.Services;

namespace Parcial.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RespuestasController : Controller
    {
        private readonly IRespuestasService _respuestaService;

        public RespuestasController(IRespuestasService respuestasService)
        {
            _respuestaService = respuestasService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var respuesta = await _respuestaService.GetById(id);
            return respuesta != null ? Ok(respuesta) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Preguntas newRespuesta)
        {

            var createdRespuesta = await _respuestaService.Create(newRespuesta);
            return CreatedAtAction(nameof(GetById), new { id = createdRespuesta.id }, createdRespuesta);
        }
    }
}
