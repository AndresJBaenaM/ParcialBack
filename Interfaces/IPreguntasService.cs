using Parcial.Models;
using System.Diagnostics;

namespace Parcial.Interfaces
{
    public interface IPreguntasService
    {
        Task<List<Preguntas>> GetByEstado(String Estado);
        Task<Preguntas> GetById(Guid id);
        Task<Preguntas> Create(Preguntas pregunta);
    }
}
