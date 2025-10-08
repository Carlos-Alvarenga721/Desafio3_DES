using System.ComponentModel.DataAnnotations;

namespace Recetas_Cocina_API.DTOs
{
    public class IngredienteDto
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

        public int RecetaId { get; set; }
        
        // Relación anidada como en el ejemplo de vehículos
        public RecetaSimpleDto? Receta { get; set; }
    }

    public class CreateIngredienteDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal Cantidad { get; set; }

        [Required]
        [StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        [Required]
        public int RecetaId { get; set; }
    }

    public class UpdateIngredienteDto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public decimal Cantidad { get; set; }

        [Required]
        [StringLength(20)]
        public string UnidadMedida { get; set; } = string.Empty;

        [Required]
        public int RecetaId { get; set; }
    }
}