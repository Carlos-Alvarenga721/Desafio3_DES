using System.ComponentModel.DataAnnotations;

namespace Recetas_Cocina_API.DTOs
{
    // DTO Simple para listado de recetas - SIN relaciones anidadas
    public class RecetaSimpleDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int TiempoEstimadoPreparacion { get; set; }
    }

    // DTO Completo para cuando necesite los detalles - CON relaciones anidadas
    public class RecetaDetalleDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int TiempoEstimadoPreparacion { get; set; }

        public List<IngredienteDto> Ingredientes { get; set; } = new List<IngredienteDto>();
        public List<PasoPreparacionDto> PasosPreparacion { get; set; } = new List<PasoPreparacionDto>();
    }

    // DTOs para operaciones CRUD (mantener como están)
    public class CreateRecetaDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int TiempoEstimadoPreparacion { get; set; }
    }

    public class UpdateRecetaDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public int TiempoEstimadoPreparacion { get; set; }
    }
}