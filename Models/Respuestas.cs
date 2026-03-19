using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial.Models
{
    public class Respuestas
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid id { get; set; }

        [Required(ErrorMessage = "Debe ingresar el contenido")]
        public string contenido { get; set; }

        [Required(ErrorMessage = "Debe ingresar la categoria")]
       
        public Guid preguntaId { get; set; } = Guid.Empty;
        
        [ForeignKey("preguntaId")]
        public Guid? pregunta { get; set; }
    }
}
