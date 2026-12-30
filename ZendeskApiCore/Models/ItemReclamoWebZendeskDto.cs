namespace ZendeskApiCore.Models;
public class ItemReclamoWebZendeskDto
{
    public string? Serie { get; set; }
    public string? ArticuloId { get; set; }
    public string? Descripcion { get; set; }
    public string? ProblemaId { get; set; }
    public Guid? ProblemaGeneralId { get; set; }
}

