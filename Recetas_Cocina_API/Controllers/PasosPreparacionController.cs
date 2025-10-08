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
    public class PasosPreparacionController : ControllerBase
    {
        private readonly RecetasDbContext _context;

        public PasosPreparacionController(RecetasDbContext context)
        {
            _context = context;
        }

        // GET: api/PasosPreparacion - CON relación anidada
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PasoPreparacionDto>>> GetPasosPreparacion()
        {
            var pasos = await _context.PasosPreparacion
                .Include(p => p.Receta)
                .OrderBy(p => p.RecetaId)
                .ThenBy(p => p.Orden)
                .ToListAsync();

            var pasosDto = pasos.Select(p => new PasoPreparacionDto
            {
                Id = p.Id,
                Descripcion = p.Descripcion,
                Orden = p.Orden,
                RecetaId = p.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = p.Receta.Id,
                    Nombre = p.Receta.Nombre,
                    Descripcion = p.Receta.Descripcion,
                    TiempoEstimadoPreparacion = p.Receta.TiempoEstimadoPreparacion
                }
            });

            return Ok(pasosDto);
        }

        // GET: api/PasosPreparacion/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<PasoPreparacionDto>> GetPasoPreparacion(int id)
        {
            var paso = await _context.PasosPreparacion
                .Include(p => p.Receta)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (paso == null)
            {
                return NotFound();
            }

            var pasoDto = new PasoPreparacionDto
            {
                Id = paso.Id,
                Descripcion = paso.Descripcion,
                Orden = paso.Orden,
                RecetaId = paso.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = paso.Receta.Id,
                    Nombre = paso.Receta.Nombre,
                    Descripcion = paso.Receta.Descripcion,
                    TiempoEstimadoPreparacion = paso.Receta.TiempoEstimadoPreparacion
                }
            };

            return Ok(pasoDto);
        }

        // GET: api/PasosPreparacion/ByReceta/5
        [HttpGet("de-receta/{recetaId}")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PasoPreparacionDto>>> GetPasosByReceta(int recetaId)
        {
            var pasos = await _context.PasosPreparacion
                .Include(p => p.Receta)
                .Where(p => p.RecetaId == recetaId)
                .OrderBy(p => p.Orden)
                .ToListAsync();

            var pasosDto = pasos.Select(p => new PasoPreparacionDto
            {
                Id = p.Id,
                Descripcion = p.Descripcion,
                Orden = p.Orden,
                RecetaId = p.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = p.Receta.Id,
                    Nombre = p.Receta.Nombre,
                    Descripcion = p.Receta.Descripcion,
                    TiempoEstimadoPreparacion = p.Receta.TiempoEstimadoPreparacion
                }
            });

            return Ok(pasosDto);
        }

        // PUT: api/PasosPreparacion/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> PutPasoPreparacion(int id, UpdatePasoPreparacionDto pasoDto)
        {
            var paso = await _context.PasosPreparacion.FindAsync(id);
            if (paso == null)
            {
                return NotFound();
            }

            // Verificar que la receta existe
            var recetaExists = await _context.Recetas.AnyAsync(r => r.Id == pasoDto.RecetaId);
            if (!recetaExists)
            {
                return BadRequest("La receta especificada no existe.");
            }

            paso.Descripcion = pasoDto.Descripcion;
            paso.Orden = pasoDto.Orden;
            paso.RecetaId = pasoDto.RecetaId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PasoPreparacionExists(id))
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

        // POST: api/PasosPreparacion
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<ActionResult<PasoPreparacionDto>> PostPasoPreparacion(CreatePasoPreparacionDto pasoDto)
        {
            // Verificar que la receta existe
            var recetaExists = await _context.Recetas.AnyAsync(r => r.Id == pasoDto.RecetaId);
            if (!recetaExists)
            {
                return BadRequest("La receta especificada no existe.");
            }

            var paso = new PasoPreparacion
            {
                Descripcion = pasoDto.Descripcion,
                Orden = pasoDto.Orden,
                RecetaId = pasoDto.RecetaId
            };

            _context.PasosPreparacion.Add(paso);
            await _context.SaveChangesAsync();

            // Cargar la receta para el DTO de respuesta
            await _context.Entry(paso)
                .Reference(p => p.Receta)
                .LoadAsync();

            var createdPasoDto = new PasoPreparacionDto
            {
                Id = paso.Id,
                Descripcion = paso.Descripcion,
                Orden = paso.Orden,
                RecetaId = paso.RecetaId,
                Receta = new RecetaSimpleDto
                {
                    Id = paso.Receta.Id,
                    Nombre = paso.Receta.Nombre,
                    Descripcion = paso.Receta.Descripcion,
                    TiempoEstimadoPreparacion = paso.Receta.TiempoEstimadoPreparacion
                }
            };

            return CreatedAtAction("GetPasoPreparacion", new { id = paso.Id }, createdPasoDto);
        }

        // DELETE: api/PasosPreparacion/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeletePasoPreparacion(int id)
        {
            var paso = await _context.PasosPreparacion.FindAsync(id);
            if (paso == null)
            {
                return NotFound();
            }

            _context.PasosPreparacion.Remove(paso);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PasoPreparacionExists(int id)
        {
            return _context.PasosPreparacion.Any(e => e.Id == id);
        }
    }
}