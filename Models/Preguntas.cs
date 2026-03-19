using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial.Models
{
    public class Preguntas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el enunciado")]
        public string enunciado { get; set; }

        [Required(ErrorMessage = "Debe ingresar la categoria")]
        public string categoria { get; set; }

        public string Estado { get; set; } = "Sin resolver";
    }
}
