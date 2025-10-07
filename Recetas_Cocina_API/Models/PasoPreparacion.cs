using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Recetas_Cocina_API.Models
{
    public class PasoPreparacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public int Orden { get; set; }

        // Clave foránea
        public int RecetaId { get; set; }

        // Relación con Receta
        [ForeignKey("RecetaId")]
        public virtual Receta Receta { get; set; } = null!;
    }
}