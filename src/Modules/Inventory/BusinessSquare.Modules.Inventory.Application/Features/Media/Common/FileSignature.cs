namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Common;

/// <summary>Decides the type from the file's own bytes; the client's name and content type are not trusted.</summary>
internal static class FileSignature
{
    public const string Pdf = "application/pdf";

    public static async Task<string?> DetectAsync(Stream content, CancellationToken ct)
    {
        var header = new byte[12];
        content.Position = 0;
        var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
        content.Position = 0;
        return Detect(header.AsSpan(0, read));
    }

    private static string? Detect(ReadOnlySpan<byte> h) =>
        h.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]) ? "image/jpeg"
        : h.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]) ? "image/png"
        : h.Length >= 12 && h[..4].SequenceEqual("RIFF"u8) && h[8..12].SequenceEqual("WEBP"u8) ? "image/webp"
        : h.StartsWith("%PDF-"u8) ? Pdf
        : null;
}
