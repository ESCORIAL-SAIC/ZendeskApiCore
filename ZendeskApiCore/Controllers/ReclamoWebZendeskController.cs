using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ZendeskApiCore.Models;

namespace ZendeskApiCore.Controllers
{
    /// <summary>
    /// API Para manejo de reclamos en Zendesk desde Web.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ReclamoWebZendeskController(ESCORIALContext context, IMapper mapper, ILogger<LoginController> logger, IConfiguration configuration) : ControllerBase
    {

        // GET: api/ReclamoWebZendesk
        /// <summary>
        /// Obtiene todos los reclamos web desde Zendesk.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <returns>Una colección de reclamos web.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="200">OK. Devuelve el listado de objetos solicitado.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="404">NotFound. No se encontró el objeto solicitado.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireUserRole")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReclamoWebZendesk>>> GetReclamoWebZendesk()
        {
            try
            {
                var reclamos = await
                    (from rwz in context.ReclamosWebZendesk
                    join r in context.TrReclamos
                        on rwz.NumeroReclamo equals r.NumeroDocumento into rwzr
                    from r in rwzr.DefaultIfEmpty()
                    join f in context.Flags
                        on r.FlagId equals f.Id into rf
                    from f in rf.DefaultIfEmpty()
                    select new ReclamoWebZendesk
                    {
                        Id = rwz.Id,
                        ApellidoNombre = rwz.ApellidoNombre,
                        Dni = rwz.Dni,
                        Direccion = rwz.Direccion,
                        EntreCalles = rwz.EntreCalles,
                        LocalidadId = rwz.LocalidadId,
                        CodigoPostal = rwz.CodigoPostal,
                        Mail = rwz.Mail,
                        Telefonos = rwz.Telefonos,
                        TecnicoTipoId = rwz.TecnicoTipoId,
                        TecnicoId = rwz.TecnicoId,
                        ProductoTipoId = rwz.ProductoTipoId,
                        ProductoId = rwz.ProductoId,
                        CreatedAt = rwz.CreatedAt,
                        UserCreated = rwz.UserCreated,
                        Garantia = rwz.Garantia,
                        CasaVendedora = rwz.CasaVendedora,
                        Cargado = rwz.Cargado,
                        FechaHoraIngresoPagina = rwz.FechaHoraIngresoPagina,
                        FechaHoraIngresoCalipso = rwz.FechaHoraIngresoCalipso,
                        NumeroReclamo = rwz.NumeroReclamo,
                        Telefono2 = rwz.Telefono2,
                        FechaCompra = rwz.FechaCompra,
                        Observaciones = rwz.Observaciones,
                        ProvinciaId = rwz.ProvinciaId,
                        ItemsReclamoWebZendesk = context.ItemsReclamoWebZendesk
                            .Where(x => x.ReclamoId == rwz.Id.ToString())
                            .ToList(),

                        ReclamoAsociado = r == null ? null : new TrReclamoDto
                        {
                            NumeroDocumento = r.NumeroDocumento,
                            Estado = r.Estado,
                            Nombre = r.Nombre,
                            Flag = f
                        }
                    }).ToListAsync();
                if (reclamos is null || reclamos.IsNullOrEmpty())
                    return NotFound();
                return Ok(reclamos);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetReclamoWebZendesk");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // GET: api/ReclamoWebZendesk/5
        /// <summary>
        /// Obtiene un reclamo web específico por su ID.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <param name="id">ID del reclamo web.</param>
        /// <returns>El reclamo web encontrado.</returns>
        /// <response code="200">OK. Devuelve el objeto solicitado.</response>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="404">NotFound. No se ha encontrado el objeto solicitado.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="400">BadRequest. Error en la solicitud enviada.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireUserRole")]
        [HttpGet("{id}")]
        public async Task<ActionResult<ReclamoWebZendesk>> GetReclamoWebZendesk(int id)
        {
            try
            {
                if (id < 1)
                    return BadRequest("No se proporcionó un ID válido.");
                var reclamo = await context.ReclamosWebZendesk.FindAsync(id);
                if (reclamo is null)
                    return NotFound();
                reclamo.ItemsReclamoWebZendesk = await context.ItemsReclamoWebZendesk.Where(x => x.ReclamoId.Equals(reclamo.Id.ToString())).ToListAsync();
                reclamo.ReclamoAsociado = GetReclamoAsociado(reclamo);
                return Ok(reclamo);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetReclamoWebZendesk(id)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // PUT: api/ReclamoWebZendesk/5
        /// <summary>
        /// Actualiza un reclamo web existente en Zendesk.
        /// </summary>
        /// <remarks>Requiere autencicación. Nivel adminsitrador.</remarks>
        /// <param name="id">ID del reclamo web a actualizar.</param>
        /// <param name="reclamoWebZendeskDto">Datos del reclamo web actualizado.</param>
        /// <returns>Respuesta HTTP indicando el resultado de la actualización.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="204">NoContent. Objeto correctamente actualizado en la BD.</response>
        /// <response code="400">BadRequest. No se ha actualizado el objeto en la BD. Formato del objeto incorrecto o Id inexistente.</response>
        /// <response code="404">NotFound. No se encontró el reclamo a actualizar.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireAdministratorRole")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReclamoWebZendesk(int id, [FromBody] ReclamoWebZendeskDto reclamoWebZendeskDto)
        {
            try
            {
                if (id < 1)
                    return BadRequest();
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var reclamoWebZendeskInDb = await context.ReclamosWebZendesk
                    .FirstOrDefaultAsync(r => r.Id == id);
                if (reclamoWebZendeskInDb is null)
                    return NotFound();
                await using (var transaction = await context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        mapper.Map(reclamoWebZendeskDto, reclamoWebZendeskInDb);
                        context.Entry(reclamoWebZendeskInDb).State = EntityState.Modified;
                        await context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        await transaction.RollbackAsync();

                        if (!ReclamoWebZendeskExists(id))
                            return NotFound();
                        throw;
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método PutReclamoWebZendesk(id, reclamoWebZendeskDto)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // POST: api/ReclamoWebZendesk
        /// <summary>
        /// Crea un nuevo reclamo web en Zendesk.
        /// </summary>
        /// <remarks>
        /// Requiere autenticación. Nivel administrador.
        /// En este método se utiliza un DTO reducido para facilitar la carga de datos. La información no incluída es generada o asignada automáticamente, o es para uso interno del sistema.
        /// </remarks>
        /// <param name="reclamoWebZendeskDto">Datos del nuevo reclamo web.</param>
        /// <returns>Respuesta HTTP con el reclamo web creado.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto.</response>
        /// <response code="500">InternalServerError. Se produjo un error al crear el reclamo.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireAdministratorRole")]
        [HttpPost]
        public async Task<ActionResult<ReclamoWebZendesk>> PostReclamoWebZendesk([FromBody] ReclamoWebZendeskDto reclamoWebZendeskDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var reclamoWebZendesk = mapper.Map<ReclamoWebZendesk>(reclamoWebZendeskDto);
                reclamoWebZendesk.CreatedAt = DateTime.Now;
                reclamoWebZendesk.FechaHoraIngresoPagina = DateTime.Now;
                await using (var transaction = await context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        context.ReclamosWebZendesk.Add(reclamoWebZendesk);
                        await context.SaveChangesAsync();
                        foreach (var item in reclamoWebZendesk.ItemsReclamoWebZendesk)
                        {
                            item.ReclamoId = reclamoWebZendesk.Id.ToString();
                            context.ItemsReclamoWebZendesk.Add(item);
                        }
                        await context.SaveChangesAsync();
                        await transaction.CommitAsync();
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
                return CreatedAtAction("GetReclamoWebZendesk", new { id = reclamoWebZendesk.Id }, reclamoWebZendesk);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método PutReclamoWebZendesk(reclamoWebZendeskDto)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // DELETE: api/ReclamoWebZendesk/5
        /// <summary>
        /// Elimina un reclamo web existente en Zendesk por su ID.
        /// </summary>
        /// <remarks>
        /// Requiere autenticación. Nivel administrador.
        /// En este método se utiliza un DTO reducido para facilitar la carga de datos. La información no incluída es generada o asignada automáticamente, o es para uso interno del sistema.
        /// </remarks>
        /// <param name="id">ID del reclamo web a eliminar.</param>
        /// <returns>Respuesta HTTP indicando el resultado de la eliminación.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="204">NoContent. Objeto correctamente eliminado de la BD.</response>
        /// <response code="400">BadRequest. No se ha eliminado el objeto en la BD. Id incorrecto.</response>
        /// <response code="404">NotFound. No se encontró el elemento en la BD.</response>
        /// <response code="500">InternalServerError. Ocurrió un error al intentar eliminar el reclamo.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireAdministratorRole")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReclamoWebZendesk(int id)
        {
            try
            {
                if (id < 1)
                    return BadRequest("No se proporcionó un ID válido.");
                await using var transaction = await context.Database.BeginTransactionAsync();
                try
                {
                    var reclamoWebZendesk = await context.ReclamosWebZendesk.FindAsync(id);
                    if (reclamoWebZendesk is null)
                        return NotFound();
                    var itemsReclamoWebZendesk = await context.ItemsReclamoWebZendesk
                        .Where(x => x.ReclamoId.Equals(reclamoWebZendesk.Id.ToString()))
                        .ToListAsync();
                    context.ReclamosWebZendesk.Remove(reclamoWebZendesk);
                    foreach (var item in itemsReclamoWebZendesk)
                        context.ItemsReclamoWebZendesk.Remove(item);
                    var adjuntos = await context.AdjuntosReclamo.Where(x => x.ReclamoId == id).ToListAsync();
                    context.AdjuntosReclamo.RemoveRange(adjuntos);
                    await context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    // Los archivos van después del commit: si algo falla antes, no se pierde ninguno.
                    foreach (var adjunto in adjuntos)
                    {
                        try
                        {
                            System.IO.File.Delete(RutaCompletaAdjunto(adjunto.Ruta));
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Reclamo {ReclamoId} borrado, pero quedó en disco el adjunto {Ruta}", id, adjunto.Ruta);
                        }
                    }
                    return NoContent();
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método DeleteReclamoWebZendesk(id)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // POST: api/ReclamoWebZendesk/5/adjunto
        /// <summary>
        /// Sube un archivo adjunto (jpg, png o pdf) a un reclamo web existente.
        /// </summary>
        /// <remarks>
        /// Requiere autenticación. Nivel administrador.
        /// Un archivo por solicitud (multipart/form-data, campo "archivo"). Máximo 10 MB por archivo y 5 adjuntos por reclamo.
        /// </remarks>
        /// <param name="id">ID del reclamo web.</param>
        /// <param name="archivo">Archivo a adjuntar.</param>
        /// <returns>Los datos del adjunto creado.</returns>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="201">Created. Adjunto guardado correctamente.</response>
        /// <response code="400">BadRequest. Id inválido, archivo faltante, vacío, demasiado grande, de tipo no permitido o se superó la cantidad máxima.</response>
        /// <response code="404">NotFound. No se encontró el reclamo.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="413">PayloadTooLarge. La solicitud supera el tamaño máximo permitido.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireAdministratorRole")]
        [HttpPost("{id}/adjunto")]
        [RequestSizeLimit(LimiteRequestAdjunto)]
        [RequestFormLimits(MultipartBodyLengthLimit = LimiteRequestAdjunto)]
        public async Task<ActionResult<AdjuntoReclamoDto>> PostAdjunto(int id, IFormFile archivo)
        {
            try
            {
                if (id < 1)
                    return BadRequest("No se proporcionó un ID válido.");
                if (!await context.ReclamosWebZendesk.AnyAsync(x => x.Id == id))
                    return NotFound();
                if (archivo is null)
                    return BadRequest("No se envió ningún archivo.");
                // ponytail: el conteo no es atómico; dos subidas simultáneas podrían pasar de 5. Agregar lock/constraint si pasa en la práctica.
                var cantidadActual = await context.AdjuntosReclamo.CountAsync(x => x.ReclamoId == id);
                var error = AdjuntoValidador.Validar(archivo.FileName, archivo.Length, archivo.ContentType, cantidadActual);
                if (error is not null)
                    return BadRequest(error);
                var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
                var cabecera = new byte[8];
                await using (var lectura = archivo.OpenReadStream())
                {
                    var leidos = await lectura.ReadAtLeastAsync(cabecera, cabecera.Length, throwOnEndOfStream: false);
                    if (!AdjuntoValidador.FirmaValida(cabecera.AsSpan(0, leidos), extension))
                        return BadRequest("El contenido del archivo no coincide con su extensión.");
                }

                // El nombre en disco lo genera el servidor; el nombre del cliente solo se guarda como dato.
                var ruta = $"{Guid.NewGuid()}{extension}";
                await using (var origen = archivo.OpenReadStream())
                    await AccederArchivoAdjuntoAsync(ruta, origen);
                var adjunto = new AdjuntoReclamo
                {
                    ReclamoId = id,
                    NombreOriginal = Path.GetFileName(archivo.FileName),
                    Ruta = ruta,
                    Mime = AdjuntoValidador.TiposPermitidos[extension],
                    Tamano = archivo.Length,
                    Fecha = DateTime.Now
                };
                try
                {
                    context.AdjuntosReclamo.Add(adjunto);
                    await context.SaveChangesAsync();
                }
                catch (Exception)
                {
                    // Sin registro en BD el archivo queda huérfano: se borra.
                    System.IO.File.Delete(RutaCompletaAdjunto(ruta));
                    throw;
                }
                return CreatedAtAction(nameof(GetAdjunto), new { id, adjuntoId = adjunto.Id }, mapper.Map<AdjuntoReclamoDto>(adjunto));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método PostAdjunto(id, archivo)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // GET: api/ReclamoWebZendesk/5/adjuntos
        /// <summary>
        /// Obtiene el listado de adjuntos de un reclamo web.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <param name="id">ID del reclamo web.</param>
        /// <returns>Una colección de adjuntos (sin el contenido).</returns>
        /// <response code="200">OK. Devuelve el listado de objetos solicitado.</response>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="400">BadRequest. Error en la solicitud enviada.</response>
        /// <response code="404">NotFound. El reclamo no existe o no tiene adjuntos.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireUserRole")]
        [HttpGet("{id}/adjuntos")]
        public async Task<ActionResult<IEnumerable<AdjuntoReclamoDto>>> GetAdjuntos(int id)
        {
            try
            {
                if (id < 1)
                    return BadRequest("No se proporcionó un ID válido.");
                var adjuntos = await context.AdjuntosReclamo
                    .Where(x => x.ReclamoId == id)
                    .OrderBy(x => x.Id)
                    .ToListAsync();
                if (adjuntos.Count == 0)
                    return NotFound();
                return Ok(mapper.Map<List<AdjuntoReclamoDto>>(adjuntos));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetAdjuntos(id)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        // GET: api/ReclamoWebZendesk/5/adjunto/3
        /// <summary>
        /// Descarga un adjunto de un reclamo web.
        /// </summary>
        /// <remarks>Requiere autenticación. Nivel usuario.</remarks>
        /// <param name="id">ID del reclamo web.</param>
        /// <param name="adjuntoId">ID del adjunto.</param>
        /// <returns>El archivo, con su nombre original.</returns>
        /// <response code="200">OK. Devuelve el archivo solicitado.</response>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>
        /// <response code="400">BadRequest. Error en la solicitud enviada.</response>
        /// <response code="404">NotFound. No se encontró el adjunto para ese reclamo, o el archivo no está en disco.</response>
        /// <response code="403">Forbidden. Autorización denegada. No cuenta con los permisos suficientes.</response>
        /// <response code="500">InternalServerError. Error interno del servidor. Comunicarse con sistemas.</response>
        [Authorize(Policy = "RequireUserRole")]
        [HttpGet("{id}/adjunto/{adjuntoId}")]
        public async Task<IActionResult> GetAdjunto(int id, int adjuntoId)
        {
            try
            {
                if (id < 1 || adjuntoId < 1)
                    return BadRequest("No se proporcionó un ID válido.");
                var adjunto = await context.AdjuntosReclamo
                    .FirstOrDefaultAsync(x => x.Id == adjuntoId && x.ReclamoId == id);
                if (adjunto is null)
                    return NotFound();
                var contenido = await AccederArchivoAdjuntoAsync(adjunto.Ruta);
                if (contenido is null)
                {
                    logger.LogWarning("Adjunto {AdjuntoId} registrado en BD pero sin archivo en disco", adjunto.Id);
                    return NotFound();
                }
                return File(contenido, adjunto.Mime, adjunto.NombreOriginal);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error en el método GetAdjunto(id, adjuntoId)");
                return StatusCode(500, "Ocurrió un error inesperado. Contacte a sistemas.");
            }
        }

        /// <summary>
        /// Límite de la solicitud de subida de adjuntos: un archivo de 10 MB más el overhead del multipart.
        /// </summary>
        private const long LimiteRequestAdjunto = AdjuntoValidador.TamanoMaximoBytes + 1024 * 1024;

        /// <summary>
        /// Único punto de acceso al almacenamiento de adjuntos (hoy disco local, a futuro Graph/SharePoint).
        /// Con <paramref name="contenido"/> guarda el archivo; sin él lo abre para lectura.
        /// </summary>
        /// <param name="ruta">Nombre generado por el servidor (guid + extensión).</param>
        /// <param name="contenido">Contenido a guardar, o null para leer.</param>
        /// <returns>Al leer, el stream del archivo o null si no existe. Al guardar, null.</returns>
        private async Task<Stream?> AccederArchivoAdjuntoAsync(string ruta, Stream? contenido = null)
        {
            var rutaCompleta = RutaCompletaAdjunto(ruta);
            if (contenido is null)
                return System.IO.File.Exists(rutaCompleta) ? System.IO.File.OpenRead(rutaCompleta) : null;
            Directory.CreateDirectory(Path.GetDirectoryName(rutaCompleta)!);
            await using var destino = new FileStream(rutaCompleta, FileMode.CreateNew);
            await contenido.CopyToAsync(destino);
            return null;
        }

        /// <summary>
        /// Arma la ruta absoluta de un adjunto dentro de la carpeta configurada en Adjuntos:Ruta, sin permitir salir de ella.
        /// </summary>
        /// <param name="ruta">Nombre del archivo en disco.</param>
        /// <returns>Ruta absoluta.</returns>
        private string RutaCompletaAdjunto(string ruta)
        {
            var carpeta = configuration["Adjuntos:Ruta"];
            if (string.IsNullOrWhiteSpace(carpeta))
                throw new InvalidOperationException("No está configurada la carpeta de adjuntos (Adjuntos:Ruta).");
            carpeta = Path.TrimEndingDirectorySeparator(Path.GetFullPath(carpeta));
            var rutaCompleta = Path.GetFullPath(Path.Combine(carpeta, ruta));
            if (!rutaCompleta.StartsWith(carpeta + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidOperationException("Ruta de adjunto fuera de la carpeta configurada.");
            return rutaCompleta;
        }

        /// <summary>
        /// Verifica si existe un reclamo web en Zendesk por su ID.
        /// </summary>
        /// <param name="id">ID del reclamo web a verificar.</param>
        /// <returns>True si el reclamo web existe; false en caso contrario.</returns>
        private bool ReclamoWebZendeskExists(int? id)
        {
            return context.ReclamosWebZendesk.Any(e => e.Id == id);
        }

        private TrReclamoDto? GetReclamoAsociado(ReclamoWebZendesk reclamoWebZendesk)
        {
            if (string.IsNullOrEmpty(reclamoWebZendesk.NumeroReclamo))
                return null;
            var trReclamo = context.TrReclamos
                .FirstOrDefault(x => x.NumeroDocumento.Equals(reclamoWebZendesk.NumeroReclamo.ToString()));
            if (trReclamo is null)
                return new TrReclamoDto();
            var trReclamoDto = mapper.Map<TrReclamoDto>(trReclamo);
            var flag = context.Flags
                .FirstOrDefault(x => x.Id.Equals(trReclamo.FlagId));
            trReclamoDto.Flag = flag;
            return trReclamoDto;
        }
    }
}
