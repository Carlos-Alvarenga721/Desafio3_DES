using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Models;
using Recetas_Cocina_API.Models.Seeds;

namespace Recetas_Cocina_API.Data
{
    public class RecetasDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>
    {
        public RecetasDbContext(DbContextOptions<RecetasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Receta> Recetas { get; set; }
        public DbSet<Ingrediente> Ingredientes { get; set; }
        public DbSet<PasoPreparacion> PasosPreparacion { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones
            modelBuilder.Entity<Ingrediente>()
                .HasOne(i => i.Receta)
                .WithMany(r => r.Ingredientes)
                .HasForeignKey(i => i.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PasoPreparacion>()
                .HasOne(p => p.Receta)
                .WithMany(r => r.PasosPreparacion)
                .HasForeignKey(p => p.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de campos decimal
            modelBuilder.Entity<Ingrediente>()
                .Property(i => i.Cantidad)
                .HasColumnType("decimal(18,2)");

            // Aplicar seeders
            RecetasSeeder.SeedData(modelBuilder);
            IngredientesSeeder.SeedData(modelBuilder);
            PasosPreparacionSeeder.SeedData(modelBuilder);
        }
    }
}