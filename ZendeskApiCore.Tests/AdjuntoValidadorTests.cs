namespace ZendeskApiCore.Tests;

public class AdjuntoValidadorTests
{
    [Theory]
    [InlineData("foto.jpg", "image/jpeg")]
    [InlineData("FOTO.JPEG", "image/jpeg")]
    [InlineData("captura.png", "image/png")]
    [InlineData("factura.pdf", "application/pdf")]
    public void Validar_ArchivoPermitido_DevuelveNull(string nombre, string contentType) =>
        Assert.Null(AdjuntoValidador.Validar(nombre, 1024, contentType, 0));

    [Fact]
    public void Validar_ExactamenteDiezMB_EsValido() =>
        Assert.Null(AdjuntoValidador.Validar("a.pdf", AdjuntoValidador.TamanoMaximoBytes, "application/pdf", 0));

    [Fact]
    public void Validar_MasDeDiezMB_DevuelveError() =>
        Assert.NotNull(AdjuntoValidador.Validar("a.pdf", AdjuntoValidador.TamanoMaximoBytes + 1, "application/pdf", 0));

    [Fact]
    public void Validar_ArchivoVacio_DevuelveError() =>
        Assert.NotNull(AdjuntoValidador.Validar("a.pdf", 0, "application/pdf", 0));

    [Fact]
    public void Validar_CuatroExistentes_PermiteElQuinto() =>
        Assert.Null(AdjuntoValidador.Validar("a.pdf", 10, "application/pdf", 4));

    [Fact]
    public void Validar_CincoExistentes_DevuelveError() =>
        Assert.NotNull(AdjuntoValidador.Validar("a.pdf", 10, "application/pdf", 5));

    [Theory]
    [InlineData("script.exe", "application/octet-stream")]
    [InlineData("foto.gif", "image/gif")]
    [InlineData("sinextension", "image/png")]
    [InlineData("doble.pdf.exe", "application/pdf")]
    [InlineData(null, "application/pdf")]
    public void Validar_ExtensionNoPermitida_DevuelveError(string? nombre, string contentType) =>
        Assert.NotNull(AdjuntoValidador.Validar(nombre, 10, contentType, 0));

    [Fact]
    public void Validar_NombreMayorA255_DevuelveError() =>
        Assert.NotNull(AdjuntoValidador.Validar(new string('a', 252) + ".pdf", 10, "application/pdf", 0));

    [Theory]
    [InlineData("foto.jpg", "image/png")]
    [InlineData("factura.pdf", "image/jpeg")]
    [InlineData("foto.png", null)]
    public void Validar_ContentTypeNoCoincide_DevuelveError(string nombre, string? contentType) =>
        Assert.NotNull(AdjuntoValidador.Validar(nombre, 10, contentType, 0));

    [Theory]
    [InlineData(new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }, ".jpg")]
    [InlineData(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D }, ".png")]
    [InlineData(new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D }, ".pdf")]
    public void FirmaValida_FirmaCorrecta_DevuelveTrue(byte[] cabecera, string extension) =>
        Assert.True(AdjuntoValidador.FirmaValida(cabecera, extension));

    [Theory]
    [InlineData(new byte[] { 0x4D, 0x5A, 0x90, 0x00 }, ".pdf")]
    [InlineData(new byte[] { 0x25, 0x50, 0x44, 0x46 }, ".png")]
    [InlineData(new byte[] { 0xFF }, ".jpg")]
    [InlineData(new byte[0], ".pdf")]
    public void FirmaValida_FirmaIncorrecta_DevuelveFalse(byte[] cabecera, string extension) =>
        Assert.False(AdjuntoValidador.FirmaValida(cabecera, extension));
}
