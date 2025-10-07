using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Data;
using Recetas_Cocina_API.DTOs;
using Recetas_Cocina_API.Models;

namespace Recetas_Cocina_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecetasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RecetasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Recetas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecetaDto>>> GetRecetas()
        {
            var recetas = await _context.Recetas
                .Include(r => r.Ingredientes)
                .Include(r => r.PasosPreparacion.OrderBy(p => p.Orden))
                .ToListAsync();

            var recetasDto = recetas.Select(r => new RecetaDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion,
                TiempoEstimadoPreparacion = r.TiempoEstimadoPreparacion,
                Ingredientes = r.Ingredientes.Select(i => new IngredienteDto
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    Cantidad = i.Cantidad,
                    UnidadMedida = i.UnidadMedida,
                    RecetaId = i.RecetaId
                }).ToList(),
                PasosPreparacion = r.PasosPreparacion.Select(p => new PasoPreparacionDto
                {
                    Id = p.Id,
                    Descripcion = p.Descripcion,
                    Orden = p.Orden,
                    RecetaId = p.RecetaId
                }).ToList()
            });

            return Ok(recetasDto);
        }

        // GET: api/Recetas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RecetaDto>> GetReceta(int id)
        {
            var receta = await _context.Recetas
                .Include(r => r.Ingredientes)
                .Include(r => r.PasosPreparacion.OrderBy(p => p.Orden))
                .FirstOrDefaultAsync(r => r.Id == id);

            if (receta == null)
            {
                return NotFound();
            }

            var recetaDto = new RecetaDto
            {
                Id = receta.Id,
                Nombre = receta.Nombre,
                Descripcion = receta.Descripcion,
                TiempoEstimadoPreparacion = receta.TiempoEstimadoPreparacion,
                Ingredientes = receta.Ingredientes.Select(i => new IngredienteDto
                {
                    Id = i.Id,
                    Nombre = i.Nombre,
                    Cantidad = i.Cantidad,
                    UnidadMedida = i.UnidadMedida,
                    RecetaId = i.RecetaId
                }).ToList(),
                PasosPreparacion = receta.PasosPreparacion.Select(p => new PasoPreparacionDto
                {
                    Id = p.Id,
                    Descripcion = p.Descripcion,
                    Orden = p.Orden,
                    RecetaId = p.RecetaId
                }).ToList()
            };

            return Ok(recetaDto);
        }

        // PUT: api/Recetas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReceta(int id, UpdateRecetaDto recetaDto)
        {
            var receta = await _context.Recetas.FindAsync(id);
            if (receta == null)
            {
                return NotFound();
            }

            receta.Nombre = recetaDto.Nombre;
            receta.Descripcion = recetaDto.Descripcion;
            receta.TiempoEstimadoPreparacion = recetaDto.TiempoEstimadoPreparacion;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecetaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Recetas
        [HttpPost]
        public async Task<ActionResult<RecetaDto>> PostReceta(CreateRecetaDto recetaDto)
        {
            var receta = new Receta
            {
                Nombre = recetaDto.Nombre,
                Descripcion = recetaDto.Descripcion,
                TiempoEstimadoPreparacion = recetaDto.TiempoEstimadoPreparacion
            };

            _context.Recetas.Add(receta);
            await _context.SaveChangesAsync();

            var createdRecetaDto = new RecetaDto
            {
                Id = receta.Id,
                Nombre = receta.Nombre,
                Descripcion = receta.Descripcion,
                TiempoEstimadoPreparacion = receta.TiempoEstimadoPreparacion,
                Ingredientes = new List<IngredienteDto>(),
                PasosPreparacion = new List<PasoPreparacionDto>()
            };

            return CreatedAtAction("GetReceta", new { id = receta.Id }, createdRecetaDto);
        }

        // DELETE: api/Recetas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceta(int id)
        {
            var receta = await _context.Recetas.FindAsync(id);
            if (receta == null)
            {
                return NotFound();
            }

            _context.Recetas.Remove(receta);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RecetaExists(int id)
        {
            return _context.Recetas.Any(e => e.Id == id);
        }
    }
}