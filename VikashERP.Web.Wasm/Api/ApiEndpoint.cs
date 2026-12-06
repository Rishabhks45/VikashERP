namespace VikashERP.Web.Wasm.Api;

internal static class ApiEndpoint
{
    private const string ProductionWebHost = "vikashironix.tryasp.net";
    private const string ProductionApiBase = "https://vikashironix-api.runasp.net/";

    public static Uri Resolve(string webBaseAddress, string? configuredApiBase)
    {
        var configured = configuredApiBase?.Trim();
        // Only the known HTTPS deployment defaults to the live API.
        // Local and other deployments retain their existing same-origin behavior.
        var isProductionWeb = Uri.TryCreate(webBaseAddress, UriKind.Absolute, out var webUri)
            && webUri.Scheme == Uri.UriSchemeHttps && webUri.IsDefaultPort
            && webUri.Host.Equals(ProductionWebHost, StringComparison.OrdinalIgnoreCase);
        var apiBase = string.IsNullOrEmpty(configured)
            ? (isProductionWeb ? ProductionApiBase : webBaseAddress)
            : configured;

        if (!Uri.TryCreate(apiBase.TrimEnd('/') + "/", UriKind.Absolute, out var apiUri)
            || (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("Configure ApiSettings:BaseUrl as an absolute HTTP(S) URL.");
        }

        return apiUri;
    }
}
