#nullable disable
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZendeskApiCore.Models;

/// <summary>
/// Problema general que elige el cliente web al cargar un reclamo.
/// </summary>
[Table("problemageneral", Schema = "web")]
public class ProblemaGeneral
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; }

    [Column("codigo")]
    [StringLength(20)]
    public string Codigo { get; set; }

    [Column("nombre")]
    [StringLength(120)]
    public string Nombre { get; set; }
}
