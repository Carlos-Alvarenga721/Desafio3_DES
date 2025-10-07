using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Recetas_Cocina_API.Models
{
    public class Ingrediente
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal Cantidad { get; set; }

        [Required]
        [StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        // Clave foránea
        public int RecetaId { get; set; }

        // Relación con Receta
        [ForeignKey("RecetaId")]
        public virtual Receta Receta { get; set; } = null!;
    }
}