using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recetas_Cocina_API.Data;
using Recetas_Cocina_API.DTOs;
using Recetas_Cocina_API.Models;

namespace Recetas_Cocina_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientesController : ControllerBase
    {
        private readonly RecetasDbContext _context;

        public IngredientesController(RecetasDbContext context)
        {
            _context = context;
        }

        // GET: api/Ingredientes - CON relación anidada como en el ejemplo de Modelos
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<IngredienteDto>>> GetIngredientes()
        {
            var ingredientes = await _context.Ingredientes
                .Include(i => i.Receta)
                .ToListAsync();

            var ingredientesDto = ingredientes.Select(i => new IngredienteDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                Cantidad = i.Cantidad,
                UnidadMedida = i.UnidadMedida,
                RecetaId = i.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = i.Receta.Id,
                    Nombre = i.Receta.Nombre,
                    Descripcion = i.Receta.Descripcion,
                    TiempoEstimadoPreparacion = i.Receta.TiempoEstimadoPreparacion
                }
            });

            return Ok(ingredientesDto);
        }

        // GET: api/Ingredientes/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<IngredienteDto>> GetIngrediente(int id)
        {
            var ingrediente = await _context.Ingredientes
                .Include(i => i.Receta)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingrediente == null)
            {
                return NotFound();
            }

            var ingredienteDto = new IngredienteDto
            {
                Id = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Cantidad = ingrediente.Cantidad,
                UnidadMedida = ingrediente.UnidadMedida,
                RecetaId = ingrediente.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = ingrediente.Receta.Id,
                    Nombre = ingrediente.Receta.Nombre,
                    Descripcion = ingrediente.Receta.Descripcion,
                    TiempoEstimadoPreparacion = ingrediente.Receta.TiempoEstimadoPreparacion
                }
            };

            return Ok(ingredienteDto);
        }

        // GET: api/Ingredientes/ByReceta/5
        [HttpGet("de-receta/{recetaId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<IngredienteDto>>> GetIngredientesByReceta(int recetaId)
        {
            var ingredientes = await _context.Ingredientes
                .Include(i => i.Receta)
                .Where(i => i.RecetaId == recetaId)
                .ToListAsync();

            var ingredientesDto = ingredientes.Select(i => new IngredienteDto
            {
                Id = i.Id,
                Nombre = i.Nombre,
                Cantidad = i.Cantidad,
                UnidadMedida = i.UnidadMedida,
                RecetaId = i.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = i.Receta.Id,
                    Nombre = i.Receta.Nombre,
                    Descripcion = i.Receta.Descripcion,
                    TiempoEstimadoPreparacion = i.Receta.TiempoEstimadoPreparacion
                }
            });

            return Ok(ingredientesDto);
        }

        // PUT: api/Ingredientes/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutIngrediente(int id, UpdateIngredienteDto ingredienteDto)
        {
            var ingrediente = await _context.Ingredientes.FindAsync(id);
            if (ingrediente == null)
            {
                return NotFound();
            }

            // Verificar que la receta existe
            var recetaExists = await _context.Recetas.AnyAsync(r => r.Id == ingredienteDto.RecetaId);
            if (!recetaExists)
            {
                return BadRequest("La receta especificada no existe.");
            }

            ingrediente.Nombre = ingredienteDto.Nombre;
            ingrediente.Cantidad = ingredienteDto.Cantidad;
            ingrediente.UnidadMedida = ingredienteDto.UnidadMedida;
            ingrediente.RecetaId = ingredienteDto.RecetaId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IngredienteExists(id))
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

        // POST: api/Ingredientes
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<IngredienteDto>> PostIngrediente(CreateIngredienteDto ingredienteDto)
        {
            // Verificar que la receta existe
            var recetaExists = await _context.Recetas.AnyAsync(r => r.Id == ingredienteDto.RecetaId);
            if (!recetaExists)
            {
                return BadRequest("La receta especificada no existe.");
            }

            var ingrediente = new Ingrediente
            {
                Nombre = ingredienteDto.Nombre,
                Cantidad = ingredienteDto.Cantidad,
                UnidadMedida = ingredienteDto.UnidadMedida,
                RecetaId = ingredienteDto.RecetaId
            };

            _context.Ingredientes.Add(ingrediente);
            await _context.SaveChangesAsync();

            // Cargar la receta para el DTO de respuesta
            await _context.Entry(ingrediente)
                .Reference(i => i.Receta)
                .LoadAsync();

            var createdIngredienteDto = new IngredienteDto
            {
                Id = ingrediente.Id,
                Nombre = ingrediente.Nombre,
                Cantidad = ingrediente.Cantidad,
                UnidadMedida = ingrediente.UnidadMedida,
                RecetaId = ingrediente.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = ingrediente.Receta.Id,
                    Nombre = ingrediente.Receta.Nombre,
                    Descripcion = ingrediente.Receta.Descripcion,
                    TiempoEstimadoPreparacion = ingrediente.Receta.TiempoEstimadoPreparacion
                }
            };

            return CreatedAtAction("GetIngrediente", new { id = ingrediente.Id }, createdIngredienteDto);
        }

        // DELETE: api/Ingredientes/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteIngrediente(int id)
        {
            var ingrediente = await _context.Ingredientes.FindAsync(id);
            if (ingrediente == null)
            {
                return NotFound();
            }

            _context.Ingredientes.Remove(ingrediente);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IngredienteExists(int id)
        {
            return _context.Ingredientes.Any(e => e.Id == id);
        }
    }
}