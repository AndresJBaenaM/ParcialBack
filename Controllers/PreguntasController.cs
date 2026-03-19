using Microsoft.AspNetCore.Mvc;
using Parcial.Interfaces;
using Parcial.Models;
using Parcial.Services;
using System.Diagnostics;

namespace Parcial.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreguntasController : Controller
    {
        private readonly IPreguntasService _preguntaService;

        public PreguntasController(IPreguntasService preguntasService)
        {
            _preguntaService = preguntasService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("{Estado}")]
        public async Task<IActionResult> GetByEstado(String Estado)
        {
            var pregunta = await _preguntaService.GetByEstado(Estado);
            return pregunta != null ? Ok(pregunta) : NotFound();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var pregunta = await _preguntaService.GetById(id);
            return pregunta != null ? Ok(pregunta) : NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Preguntas newPregunta)
        {

            var createdPregunta = await _preguntaService.Create(newPregunta);
            return CreatedAtAction(nameof(GetById), new { id = createdPregunta.id }, createdPregunta);
        }
    }
}
