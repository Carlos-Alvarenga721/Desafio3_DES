using System.ComponentModel.DataAnnotations;

namespace Recetas_Cocina_API.Models
{
    public class Receta
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Nombre { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Display(Name = "Tiempo de Preparación (minutos)")]
        public int TiempoEstimadoPreparacion { get; set; }

        // Relaciones
        public virtual ICollection<Ingrediente> Ingredientes { get; set; } = new List<Ingrediente>();
        public virtual ICollection<PasoPreparacion> PasosPreparacion { get; set; } = new List<PasoPreparacion>();
    }
}