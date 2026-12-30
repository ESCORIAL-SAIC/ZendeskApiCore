namespace ZendeskApiCore.Models;

/// <summary>
/// Problema general que elige el cliente web al cargar un reclamo.
/// </summary>
public class ProblemaGeneralDto
{
    /// <summary>
    /// Id del problema general.
    /// </summary>
    public Guid Id { get; set; }
    /// <summary>
    /// Código corto estable (PG-01..PG-09).
    /// </summary>
    public string? Codigo { get; set; }
    /// <summary>
    /// Nombre a mostrar.
    /// </summary>
    public string? Nombre { get; set; }
}
