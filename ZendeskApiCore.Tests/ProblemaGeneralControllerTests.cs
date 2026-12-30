using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using ZendeskApiCore.Controllers;
using ZendeskApiCore.Models;

namespace ZendeskApiCore.Tests;

public class ProblemaGeneralControllerTests : IDisposable
{
    private readonly BdMemoria _bd = new();
    private readonly ESCORIALContext _ctx;
    private readonly ProblemaGeneralController _ctrl;

    public ProblemaGeneralControllerTests()
    {
        _ctx = _bd.Contexto();
        _ctrl = new ProblemaGeneralController(_ctx, NullLogger<ProblemaGeneralController>.Instance);
    }

    public void Dispose() { _ctx.Dispose(); _bd.Dispose(); }

    private static Guid IdDe(int n) => Guid.Parse($"6f1c2a10-000{n}-4c3e-9a51-00000000000{n}");

    // SQLite compara Guid como texto en mayúsculas.
    private void Sembrar(int cantidad)
    {
        for (var i = 1; i <= cantidad; i++)
            _bd.Ejecutar($"INSERT INTO problemageneral VALUES ('{IdDe(i).ToString().ToUpperInvariant()}', 'PG-0{i}', 'Nombre {i}')");
    }

    [Fact]
    public async Task GetTodos_ConNueveFilas_DevuelveLasNueveOrdenadasPorCodigo()
    {
        Sembrar(9);
        var ok = Assert.IsType<OkObjectResult>((await _ctrl.GetProblemaGeneral()).Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<ProblemaGeneralDto>>(ok.Value).ToList();
        Assert.Equal(9, lista.Count);
        Assert.Equal(Enumerable.Range(1, 9).Select(i => $"PG-0{i}"), lista.Select(p => p.Codigo));
        Assert.Equal(IdDe(1), lista[0].Id);
        Assert.Equal("Nombre 1", lista[0].Nombre);
    }

    [Fact]
    public async Task GetTodos_TablaVacia_Devuelve404() =>
        Assert.IsType<NotFoundResult>((await _ctrl.GetProblemaGeneral()).Result);

    [Fact]
    public async Task GetPorId_Existente_DevuelveElProblema()
    {
        Sembrar(9);
        var ok = Assert.IsType<OkObjectResult>((await _ctrl.GetProblemaGeneral(IdDe(3))).Result);
        var dto = Assert.IsType<ProblemaGeneralDto>(ok.Value);
        Assert.Equal("PG-03", dto.Codigo);
    }

    [Fact]
    public async Task GetPorId_Inexistente_Devuelve404()
    {
        Sembrar(9);
        Assert.IsType<NotFoundResult>((await _ctrl.GetProblemaGeneral(Guid.NewGuid())).Result);
    }

    [Fact]
    public async Task GetPorId_GuidEmpty_Devuelve400() =>
        Assert.IsType<BadRequestObjectResult>((await _ctrl.GetProblemaGeneral(Guid.Empty)).Result);

    [Fact]
    public async Task GetTodos_ErrorDeBD_Devuelve500()
    {
        _ctx.Dispose(); // contexto descartado: la consulta lanza
        var r = (await _ctrl.GetProblemaGeneral()).Result;
        Assert.Equal(500, Assert.IsType<ObjectResult>(r).StatusCode);
    }
}
