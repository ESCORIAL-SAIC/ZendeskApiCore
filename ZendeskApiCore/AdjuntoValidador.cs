namespace ZendeskApiCore
{
    /// <summary>
    /// Reglas de validación de adjuntos de reclamos. Puras, sin acceso a disco ni BD.
    /// </summary>
    public static class AdjuntoValidador
    {
        /// <summary>
        /// Tamaño máximo por archivo: 10 MB.
        /// </summary>
        public const long TamanoMaximoBytes = 10 * 1024 * 1024;

        /// <summary>
        /// Cantidad máxima de adjuntos por reclamo.
        /// </summary>
        public const int MaximoPorReclamo = 5;

        /// <summary>
        /// Extensiones permitidas y su tipo de contenido esperado.
        /// </summary>
        public static readonly IReadOnlyDictionary<string, string> TiposPermitidos =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".png"] = "image/png",
                [".pdf"] = "application/pdf"
            };

        /// <summary>
        /// Valida un adjunto antes de guardarlo.
        /// </summary>
        /// <param name="nombreArchivo">Nombre enviado por el cliente (solo se usa su extensión).</param>
        /// <param name="tamanoBytes">Tamaño del archivo en bytes.</param>
        /// <param name="contentType">Tipo de contenido declarado por el cliente.</param>
        /// <param name="cantidadActual">Cantidad de adjuntos que ya tiene el reclamo.</param>
        /// <returns>Mensaje de error, o null si el adjunto es válido.</returns>
        public static string? Validar(string? nombreArchivo, long tamanoBytes, string? contentType, int cantidadActual)
        {
            if (cantidadActual >= MaximoPorReclamo)
                return $"El reclamo ya tiene el máximo de {MaximoPorReclamo} adjuntos.";
            if (tamanoBytes <= 0)
                return "El archivo está vacío.";
            if (tamanoBytes > TamanoMaximoBytes)
                return "El archivo supera el tamaño máximo de 10 MB.";
            if (Path.GetFileName(nombreArchivo ?? string.Empty).Length > 255)
                return "El nombre del archivo no puede superar los 255 caracteres.";
            var extension = Path.GetExtension(nombreArchivo ?? string.Empty);
            if (!TiposPermitidos.TryGetValue(extension, out var tipoEsperado))
                return "Extensión no permitida. Solo se aceptan jpg, jpeg, png y pdf.";
            if (!string.Equals(contentType, tipoEsperado, StringComparison.OrdinalIgnoreCase))
                return "El tipo de contenido no coincide con la extensión del archivo.";
            return null;
        }

        /// <summary>
        /// Verifica que los primeros bytes del archivo correspondan a la extensión (el content-type lo declara el cliente).
        /// </summary>
        /// <param name="cabecera">Primeros bytes del archivo (al menos 4).</param>
        /// <param name="extension">Extensión ya validada con <see cref="Validar"/>.</param>
        /// <returns>True si la firma coincide.</returns>
        public static bool FirmaValida(ReadOnlySpan<byte> cabecera, string extension) =>
            extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => cabecera.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
                ".png" => cabecera.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
                ".pdf" => cabecera.StartsWith("%PDF"u8),
                _ => false
            };
    }
}
