#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZendeskApiCore.Models;

/// <summary>
/// Metadata de un archivo adjunto a un reclamo web. El archivo se guarda fuera de la BD.
/// </summary>
[Table("adjuntoreclamo", Schema = "web")]
public class AdjuntoReclamo
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("reclamo_id")]
    public int ReclamoId { get; set; }

    [Column("nombre_original")]
    [StringLength(255)]
    public string NombreOriginal { get; set; }

    /// <summary>
    /// Nombre generado por el servidor (guid + extensión), relativo a la carpeta de adjuntos.
    /// </summary>
    [Column("ruta")]
    [StringLength(500)]
    public string Ruta { get; set; }

    [Column("mime")]
    [StringLength(100)]
    public string Mime { get; set; }

    [Column("tamano")]
    public long Tamano { get; set; }

    [Column("fecha")]
    public DateTime Fecha { get; set; }
}
