using Microsoft.EntityFrameworkCore;
using Parcial.Controllers;
using Parcial.Models;

namespace Parcial.DAO
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Preguntas> Preguntas { get; set; }

        public DbSet<Respuestas> Respuestas { get; set; }

    }
}
