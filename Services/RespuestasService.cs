using Parcial.DAO;
using Parcial.Models;
using Parcial.Interfaces;

namespace Parcial.Services
{
    public class RespuestasService
    {
        private readonly ApplicationDbContext _context;

        public RespuestasService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Respuestas?> GetById(Guid id) => await _context.Respuestas.FindAsync(id);
        public async Task<Respuestas> Create(Respuestas newRespuesta)
        {
            //Agregamos el registro a la lista
            _context.Respuestas.Add(newRespuesta);
            changeStatus(newRespuesta.preguntaId);
            await _context.SaveChangesAsync();
            return newRespuesta;
        }
        private async Task<bool> changeStatus(Guid Preguntaid)
        {
            var existe = await PreguntasService.GetById(Preguntaid);
            existe.Estado = existe.Estado == "Sin resolver" ? "Resuelto" ;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
