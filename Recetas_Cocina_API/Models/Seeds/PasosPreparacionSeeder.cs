using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Models;

namespace Recetas_Cocina_API.Models.Seeds
{
    public static class PasosPreparacionSeeder
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Pasos de Preparación para Receta 1 (Ensalada César)
            modelBuilder.Entity<PasoPreparacion>().HasData(
                new PasoPreparacion { Id = 1, Descripcion = "Lavar la lechuga romana y cortarla en trozos.", Orden = 1, RecetaId = 1 },
                new PasoPreparacion { Id = 2, Descripcion = "Asar el pollo a la parrilla y cortarlo en tiras", Orden = 2, RecetaId = 1 },
                new PasoPreparacion { Id = 3, Descripcion = "Mezclar la lechuga, el pollo y el aderezo césar.", Orden = 3, RecetaId = 1 }
            );

            // Seed Pasos de Preparación para Receta 2 (Pasta Carbonara)
            modelBuilder.Entity<PasoPreparacion>().HasData(
                new PasoPreparacion { Id = 4, Descripcion = "Cocinar la pasta en agua hirviendo con sal.", Orden = 1, RecetaId = 2 },
                new PasoPreparacion { Id = 5, Descripcion = "Mezclar el huevo, la crema y el queso parmesano.", Orden = 2, RecetaId = 2 },
                new PasoPreparacion { Id = 6, Descripcion = "Añadir la mezcla a la pasta caliente.", Orden = 3, RecetaId = 2 }
            );

            // Seed Pasos de Preparación para Receta 3 (Sopa de Tomate)
            modelBuilder.Entity<PasoPreparacion>().HasData(
                new PasoPreparacion { Id = 7, Descripcion = "Cortar los tomates y hervirlos hasta que se ablanden.", Orden = 1, RecetaId = 3 },
                new PasoPreparacion { Id = 8, Descripcion = "Licuar los tomates y agregar la albahaca.", Orden = 2, RecetaId = 3 },
                new PasoPreparacion { Id = 9, Descripcion = "Cocinar por 10 minutos más y servir caliente.", Orden = 3, RecetaId = 3 }
            );
        }
    }
}