using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Models;

namespace Recetas_Cocina_API.Models.Seeds
{
    public static class IngredientesSeeder
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Ingredientes para Receta 1 (Ensalada César)
            modelBuilder.Entity<Ingrediente>().HasData(
                new Ingrediente { Id = 1, Nombre = "Lechuga romana", Cantidad = 1, UnidadMedida = "Unidad", RecetaId = 1 },
                new Ingrediente { Id = 2, Nombre = "Pollo a la parrilla", Cantidad = 200, UnidadMedida = "Gramos", RecetaId = 1 },
                new Ingrediente { Id = 3, Nombre = "Aderezo César", Cantidad = 50, UnidadMedida = "Mililitros", RecetaId = 1 }
            );

            // Seed Ingredientes para Receta 2 (Pasta Carbonara)
            modelBuilder.Entity<Ingrediente>().HasData(
                new Ingrediente { Id = 4, Nombre = "Pasta espagueti", Cantidad = 250, UnidadMedida = "Gramos", RecetaId = 2 },
                new Ingrediente { Id = 5, Nombre = "Crema de leche", Cantidad = 100, UnidadMedida = "Mililitros", RecetaId = 2 },
                new Ingrediente { Id = 6, Nombre = "Huevo", Cantidad = 1, UnidadMedida = "Unidad", RecetaId = 2 },
                new Ingrediente { Id = 7, Nombre = "Queso parmesano", Cantidad = 50, UnidadMedida = "Gramos", RecetaId = 2 }
            );

            // Seed Ingredientes para Receta 3 (Sopa de Tomate)
            modelBuilder.Entity<Ingrediente>().HasData(
                new Ingrediente { Id = 8, Nombre = "Tomates frescos", Cantidad = 500, UnidadMedida = "Gramos", RecetaId = 3 },
                new Ingrediente { Id = 9, Nombre = "Albahaca", Cantidad = 5, UnidadMedida = "Hojas", RecetaId = 3 }
            );
        }
    }
}