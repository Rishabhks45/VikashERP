using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace VikashERP.Web.Auth;

internal static class WebAuthenticationRegistration
{
    public static IServiceCollection AddWebAuthentication(this IServiceCollection services)
    {
        services.AddAuthorizationCore();
        services.AddCascadingAuthenticationState();
        services.AddSingleton<BrowserAuthenticationStateProvider>();
        services.AddSingleton<AuthenticationStateProvider>(provider =>
            provider.GetRequiredService<BrowserAuthenticationStateProvider>());
        return services;
    }
}
