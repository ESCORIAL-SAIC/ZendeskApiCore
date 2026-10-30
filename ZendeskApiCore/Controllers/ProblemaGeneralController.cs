using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZendeskApiCore.Models;

namespace ZendeskApiCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProblemaGeneralController(ESCORIALContext context, ILogger<ProblemaGeneralController> logger) : ControllerBase
    {
        // GET: api/ProblemaGeneral
        /// <summary>
        /// Obtiene los problemas generales que el cliente web puede elegir al cargar un reclamo.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <returns>Una colección de problemas generales.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="200">OK. Devuelve el listado de objetos solicitado.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="404">NotFound. Objeto no encontrado.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [HttpGet]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<IEnumerable<ProblemaGeneralDto>>> GetProblemaGeneral()
        {
            try
            {
                var problemas = await context.ProblemasGenerales
                    .OrderBy(p => p.Codigo)
                    .Select(p => new ProblemaGeneralDto
                    {
                        Id = p.Id,
                        Codigo = p.Codigo,
                        Nombre = p.Nombre
                    })
                    .ToListAsync();
                if (problemas == null || problemas.Count == 0)
                    return NotFound();
                return Ok(problemas);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetProblemaGeneral");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // GET: api/ProblemaGeneral/5
        /// <summary>
        /// Obtiene un problema general específico por su ID.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <param name="id">ID del problema general.</param>
        /// <returns>El problema general encontrado.</returns>
        /// <response code="200">OK. Devuelve el objeto solicitado.</response>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="404">NotFound. No se ha encontrado el objeto solicitado.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="400">BadRequest. Error en la solicitud.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [HttpGet("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<ProblemaGeneralDto>> GetProblemaGeneral(Guid id)
        {
            try
            {
                if (id == Guid.Empty)
                    return BadRequest("El Id proporcionado no es válido.");
                var problema = await context.ProblemasGenerales
                    .Where(p => p.Id == id)
                    .Select(p => new ProblemaGeneralDto
                    {
                        Id = p.Id,
                        Codigo = p.Codigo,
                        Nombre = p.Nombre
                    })
                    .FirstOrDefaultAsync();
                if (problema == null)
                    return NotFound();
                return Ok(problema);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetProblemaGeneral(id)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }
    }
}
