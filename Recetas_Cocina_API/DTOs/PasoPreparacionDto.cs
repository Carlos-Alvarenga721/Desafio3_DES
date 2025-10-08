using System.ComponentModel.DataAnnotations;

namespace Recetas_Cocina_API.DTOs
{
    public class PasoPreparacionDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public int Orden { get; set; }

        public int RecetaId { get; set; }
        
        // Relación anidada como en el ejemplo de vehículos
        public RecetaSimpleDto? Receta { get; set; }
    }

    public class CreatePasoPreparacionDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public int Orden { get; set; }

        [Required]
        public int RecetaId { get; set; }
    }

    public class UpdatePasoPreparacionDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 10)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        public int Orden { get; set; }

        [Required]
        public int RecetaId { get; set; }
    }
}