using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using ZendeskApiCore.Controllers;
using ZendeskApiCore.Models;

namespace ZendeskApiCore.Tests;

public class AdjuntoControllerTests : IDisposable
{
    private static readonly byte[] Pdf = "%PDF-1.4 hola"u8.ToArray();
    private readonly BdMemoria _bd = new();
    private readonly ESCORIALContext _ctx;
    private readonly string _carpeta = Path.Combine(Path.GetTempPath(), "adjuntos-test-" + Guid.NewGuid());

    public AdjuntoControllerTests()
    {
        _ctx = _bd.Contexto();
        _bd.Ejecutar("INSERT INTO reclamowebzendesk (id) VALUES (1)");
    }

    public void Dispose()
    {
        _ctx.Dispose(); _bd.Dispose();
        if (Directory.Exists(_carpeta)) Directory.Delete(_carpeta, true);
    }

    private ReclamoWebZendeskController Ctrl(string? carpeta) => new(
        _ctx, BdMemoria.Mapper(), NullLogger<LoginController>.Instance,
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Adjuntos:Ruta"] = carpeta }).Build());

    private static IFormFile Archivo(string nombre, byte[] datos, string contentType) =>
        new FormFile(new MemoryStream(datos), 0, datos.Length, "archivo", nombre) { Headers = new HeaderDictionary(), ContentType = contentType };

    private void InsertarAdjunto(string ruta) =>
        _bd.Ejecutar($"INSERT INTO adjuntoreclamo (reclamo_id, nombre_original, ruta, mime, tamano) VALUES (1, 'x.pdf', '{ruta}', 'application/pdf', 1)");

    [Fact]
    public async Task PostAdjunto_Valido_GuardaConNombreDelServidorYDevuelve201()
    {
        var r = (await Ctrl(_carpeta).PostAdjunto(1, Archivo("../../mi factura.PDF", Pdf, "application/pdf"))).Result;
        var creado = Assert.IsType<CreatedAtActionResult>(r);
        var dto = Assert.IsType<AdjuntoReclamoDto>(creado.Value);
        var enDisco = Assert.Single(Directory.GetFiles(_carpeta));
        Assert.Equal(".pdf", Path.GetExtension(enDisco));
        Assert.True(Guid.TryParse(Path.GetFileNameWithoutExtension(enDisco), out _));
        Assert.Equal(Pdf, await File.ReadAllBytesAsync(enDisco));
        Assert.Equal("mi factura.PDF", dto.NombreOriginal);
        Assert.Equal(1, _ctx.AdjuntosReclamo.Count());
    }

    [Fact]
    public async Task PostAdjunto_ReclamoInexistente_Devuelve404()
    {
        var r = (await Ctrl(_carpeta).PostAdjunto(99, Archivo("a.pdf", Pdf, "application/pdf"))).Result;
        Assert.IsType<NotFoundResult>(r);
        Assert.False(Directory.Exists(_carpeta));
    }

    [Fact]
    public async Task PostAdjunto_ReclamoInexistenteSinArchivo_Devuelve404No400()
    {
        var r = (await Ctrl(_carpeta).PostAdjunto(99, null!)).Result;
        Assert.IsType<NotFoundResult>(r);
        Assert.False(Directory.Exists(_carpeta));
    }

    [Fact]
    public async Task PostAdjunto_IdInvalido_Devuelve400() =>
        Assert.IsType<BadRequestObjectResult>((await Ctrl(_carpeta).PostAdjunto(0, Archivo("a.pdf", Pdf, "application/pdf"))).Result);

    [Fact]
    public async Task PostAdjunto_SinArchivo_Devuelve400() =>
        Assert.IsType<BadRequestObjectResult>((await Ctrl(_carpeta).PostAdjunto(1, null!)).Result);

    [Fact]
    public async Task PostAdjunto_ExtensionNoPermitida_Devuelve400SinGuardar()
    {
        var r = (await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.exe", Pdf, "application/pdf"))).Result;
        Assert.IsType<BadRequestObjectResult>(r);
        Assert.False(Directory.Exists(_carpeta));
        Assert.Empty(_ctx.AdjuntosReclamo);
    }

    [Fact]
    public async Task PostAdjunto_FirmaNoCoincideConExtension_Devuelve400SinGuardar()
    {
        var r = (await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.pdf", "MZ-ejecutable"u8.ToArray(), "application/pdf"))).Result;
        Assert.IsType<BadRequestObjectResult>(r);
        Assert.False(Directory.Exists(_carpeta));
        Assert.Empty(_ctx.AdjuntosReclamo);
    }

    [Fact]
    public async Task PostAdjunto_ReclamoYaTieneCinco_Devuelve400()
    {
        for (var i = 0; i < 5; i++) InsertarAdjunto($"{Guid.NewGuid()}.pdf");
        var r = (await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"))).Result;
        Assert.IsType<BadRequestObjectResult>(r);
        Assert.False(Directory.Exists(_carpeta));
    }

    [Fact]
    public async Task PostAdjunto_SinCarpetaConfigurada_Devuelve500()
    {
        var r = (await Ctrl(null).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"))).Result;
        Assert.Equal(500, Assert.IsType<ObjectResult>(r).StatusCode);
        Assert.Empty(_ctx.AdjuntosReclamo);
    }

    [Fact]
    public async Task GetAdjunto_RoundTrip_DevuelveElMismoContenido()
    {
        await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"));
        var id = _ctx.AdjuntosReclamo.Single().Id;
        var r = Assert.IsType<FileStreamResult>(await Ctrl(_carpeta).GetAdjunto(1, id));
        using var ms = new MemoryStream();
        await r.FileStream.CopyToAsync(ms);
        Assert.Equal(Pdf, ms.ToArray());
        Assert.Equal("application/pdf", r.ContentType);
        Assert.Equal("a.pdf", r.FileDownloadName);
    }

    [Fact]
    public async Task Adjunto_CarpetaConBarraFinal_SubeYDescarga()
    {
        var conBarra = _carpeta + Path.DirectorySeparatorChar;
        Assert.IsType<CreatedAtActionResult>((await Ctrl(conBarra).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"))).Result);
        var id = _ctx.AdjuntosReclamo.Single().Id;
        Assert.IsType<FileStreamResult>(await Ctrl(conBarra).GetAdjunto(1, id));
    }

    [Fact]
    public async Task GetAdjunto_OtroReclamo_Devuelve404()
    {
        await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"));
        var id = _ctx.AdjuntosReclamo.Single().Id;
        Assert.IsType<NotFoundResult>(await Ctrl(_carpeta).GetAdjunto(2, id));
    }

    [Fact]
    public async Task GetAdjunto_RegistroSinArchivoEnDisco_Devuelve404()
    {
        Directory.CreateDirectory(_carpeta);
        InsertarAdjunto($"{Guid.NewGuid()}.pdf");
        Assert.IsType<NotFoundResult>(await Ctrl(_carpeta).GetAdjunto(1, 1));
    }

    [Theory]
    [InlineData("../secreto.pdf")]
    [InlineData("../../etc/passwd")]
    [InlineData("/etc/passwd")]
    public async Task GetAdjunto_RutaFueraDeLaCarpeta_NoSirveElArchivo(string ruta)
    {
        Directory.CreateDirectory(_carpeta);
        // archivo real fuera de la carpeta configurada
        var fuera = Path.Combine(Path.GetDirectoryName(_carpeta)!, "secreto.pdf");
        await File.WriteAllBytesAsync(fuera, Pdf);
        try
        {
            InsertarAdjunto(ruta);
            var r = await Ctrl(_carpeta).GetAdjunto(1, 1);
            Assert.IsNotType<FileStreamResult>(r);
            Assert.Equal(500, Assert.IsType<ObjectResult>(r).StatusCode);
        }
        finally { File.Delete(fuera); }
    }

    [Fact]
    public async Task GetAdjuntos_SinAdjuntos_Devuelve404() =>
        Assert.IsType<NotFoundResult>((await Ctrl(_carpeta).GetAdjuntos(1)).Result);

    [Fact]
    public async Task GetAdjuntos_ConAdjuntos_NoExponeRuta()
    {
        InsertarAdjunto("secreta.pdf");
        var ok = Assert.IsType<OkObjectResult>((await Ctrl(_carpeta).GetAdjuntos(1)).Result);
        var lista = Assert.IsAssignableFrom<IEnumerable<AdjuntoReclamoDto>>(ok.Value).ToList();
        Assert.Single(lista);
        Assert.DoesNotContain(typeof(AdjuntoReclamoDto).GetProperties(), p => p.Name == "Ruta");
    }

    [Fact]
    public async Task DeleteReclamo_BorraSusAdjuntosDeBdYDisco_YNoLosDeOtros()
    {
        _bd.Ejecutar("INSERT INTO reclamowebzendesk (id) VALUES (2)");
        await Ctrl(_carpeta).PostAdjunto(1, Archivo("a.pdf", Pdf, "application/pdf"));
        await Ctrl(_carpeta).PostAdjunto(2, Archivo("b.pdf", Pdf, "application/pdf"));

        Assert.IsType<NoContentResult>(await Ctrl(_carpeta).DeleteReclamoWebZendesk(1));

        var queda = Assert.Single(_ctx.AdjuntosReclamo.ToList());
        Assert.Equal(2, queda.ReclamoId);
        Assert.Equal(queda.Ruta, Path.GetFileName(Assert.Single(Directory.GetFiles(_carpeta))));
    }

    [Fact]
    public async Task DeleteReclamo_SiFallaElBorradoEnDisco_IgualBorraElReclamo()
    {
        Directory.CreateDirectory(_carpeta);
        InsertarAdjunto("../afuera.pdf"); // RutaCompletaAdjunto la rechaza
        Assert.IsType<NoContentResult>(await Ctrl(_carpeta).DeleteReclamoWebZendesk(1));
        Assert.Empty(_ctx.AdjuntosReclamo);
        Assert.Empty(_ctx.ReclamosWebZendesk);
    }

    [Fact]
    public async Task DeleteReclamo_SinAdjuntosNiCarpetaConfigurada_Devuelve204() =>
        Assert.IsType<NoContentResult>(await Ctrl(null).DeleteReclamoWebZendesk(1));
}
