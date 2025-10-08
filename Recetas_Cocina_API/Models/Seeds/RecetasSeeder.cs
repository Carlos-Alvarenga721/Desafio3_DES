using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Models;

namespace Recetas_Cocina_API.Models.Seeds
{
    public static class RecetasSeeder
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Recetas
            modelBuilder.Entity<Receta>().HasData(
                new Receta
                {
                    Id = 1,
                    Nombre = "Ensalada César",
                    Descripcion = "Ensalada clásica con pollo, lechuga y aderezo César.",
                    TiempoEstimadoPreparacion = 20
                },
                new Receta
                {
                    Id = 2,
                    Nombre = "Pasta Carbonara",
                    Descripcion = "Pasta con salsa de crema, huevo y queso parmesano.",
                    TiempoEstimadoPreparacion = 30
                },
                new Receta
                {
                    Id = 3,
                    Nombre = "Sopa de Tomate",
                    Descripcion = "Sopa ligera de tomate con albahaca.",
                    TiempoEstimadoPreparacion = 40
                }
            );
        }
    }
}