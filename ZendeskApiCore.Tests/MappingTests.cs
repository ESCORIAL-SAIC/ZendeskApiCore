using ZendeskApiCore.Models;

namespace ZendeskApiCore.Tests;

public class MappingTests
{
    [Fact]
    public void ItemDto_SinProblemaGeneral_MapeaNull() =>
        Assert.Null(BdMemoria.Mapper().Map<ItemReclamoWebZendesk>(new ItemReclamoWebZendeskDto()).ProblemaGeneralId);

    [Fact]
    public void ItemDto_ConProblemaGeneral_LoConserva()
    {
        var id = Guid.NewGuid();
        Assert.Equal(id, BdMemoria.Mapper().Map<ItemReclamoWebZendesk>(new ItemReclamoWebZendeskDto { ProblemaGeneralId = id }).ProblemaGeneralId);
    }
}
