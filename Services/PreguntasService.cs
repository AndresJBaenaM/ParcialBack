using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial.DAO;
using Parcial.Interfaces;
using Parcial.Models;
using System.Diagnostics;

namespace Parcial.Services
{
    public class PreguntasService : IPreguntasService
    {
        private readonly ApplicationDbContext _context;

        public PreguntasService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Preguntas>> GetByEstado(String Estado)
        {
           return await _context.Preguntas.Where(e => e.Estado == Estado).ToListAsync();
        }
        public async Task<Preguntas?> GetById(Guid id) => await _context.Preguntas.FindAsync(id);
        public async Task<Preguntas> Create(Preguntas newPregunta)
        {
            //Agregamos el registro a la lista
            _context.Preguntas.Add(newPregunta);
            await _context.SaveChangesAsync();
            return newPregunta;
        }
    }
}
