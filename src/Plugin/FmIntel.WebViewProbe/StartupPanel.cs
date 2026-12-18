using System.Net;

namespace FmIntel.WebViewProbe;

internal static class StartupPanel
{
    private static readonly string Template = ReadTemplate();

    internal static string Render(string token, string? failure) => Template
        .Replace("{{TOKEN}}", token, StringComparison.Ordinal)
        .Replace("{{STATE}}", failure is null ? "starting" : "failed", StringComparison.Ordinal)
        .Replace("{{TITLE}}", failure is null ? "Starting FM Intel…" : "FM Intel couldn’t start", StringComparison.Ordinal)
        .Replace("{{RETRY_VISIBILITY}}", failure is null ? "hidden" : "", StringComparison.Ordinal)
        .Replace("{{MESSAGE}}", WebUtility.HtmlEncode(failure ?? "Connecting to local services."), StringComparison.Ordinal);

    private static string ReadTemplate()
    {
        using var stream = typeof(StartupPanel).Assembly.GetManifestResourceStream("FmIntel.StartupPanel.html")!;
        using var reader = new StreamReader(stream);
        // Startup uses NavigateToString before the workspace can serve its font.
        using var font = typeof(StartupPanel).Assembly.GetManifestResourceStream("FmIntel.StartupPanel.woff2")!;
        using var bytes = new MemoryStream();
        font.CopyTo(bytes);
        return reader.ReadToEnd().Replace("{{FONT}}", Convert.ToBase64String(bytes.ToArray()), StringComparison.Ordinal);
    }
}
