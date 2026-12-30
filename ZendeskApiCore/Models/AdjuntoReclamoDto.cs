namespace ZendeskApiCore.Models;

/// <summary>
/// Datos públicos de un adjunto de reclamo (sin la ruta en disco).
/// </summary>
public class AdjuntoReclamoDto
{
    /// <summary>
    /// Id del adjunto.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Id del reclamo web al que pertenece.
    /// </summary>
    public int ReclamoId { get; set; }
    /// <summary>
    /// Nombre del archivo tal como lo subió el cliente.
    /// </summary>
    public string? NombreOriginal { get; set; }
    /// <summary>
    /// Tipo de contenido (image/jpeg, image/png o application/pdf).
    /// </summary>
    public string? Mime { get; set; }
    /// <summary>
    /// Tamaño en bytes.
    /// </summary>
    public long Tamano { get; set; }
    /// <summary>
    /// Fecha de carga.
    /// </summary>
    public DateTime Fecha { get; set; }
}
