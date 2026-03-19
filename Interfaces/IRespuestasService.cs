using Parcial.Models;

namespace Parcial.Interfaces
{
    public interface IRespuestasService
    {
        Task<Respuestas> GetById(Guid id);
        Task<Respuestas> Create(Preguntas pregunta);
    }
}
