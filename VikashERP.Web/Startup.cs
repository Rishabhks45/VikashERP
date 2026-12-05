using FluentValidation;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using VikashERP.Web.Validation;
using VikashERP.Web.Auth;
using VikashERP.Web.Services;
using VikashERP.Web.Services.Interfaces;
using Cropper.Blazor.Extensions;

namespace VikashERP.Web;

internal static class DependencyInjection
{
    public static void AddServices(this WebAssemblyHostBuilder builder)
    {
        var configured = builder.Configuration["ApiSettings:BaseUrl"]?.Trim();
        var apiBaseUrl = string.IsNullOrEmpty(configured) ? builder.HostEnvironment.BaseAddress : configured;

        if (!Uri.TryCreate(apiBaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var apiUri) ||
            (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException("Configure ApiSettings:BaseUrl as an absolute HTTP(S) URL.");
        }

        builder.Services.AddHttpClient("VikashERP.Api.Anonymous", client => client.BaseAddress = apiUri);
        builder.Services.AddHttpClient("VikashERP.Api", client => client.BaseAddress = apiUri)
            .AddHttpMessageHandler<JwtTokenHandler>();
        builder.Services.AddTransient<JwtTokenHandler>();
        builder.Services.AddAuthorizationCore();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddSingleton<BrowserAuthenticationStateProvider>();
        builder.Services.AddSingleton<AuthenticationStateProvider>(services =>
            services.GetRequiredService<BrowserAuthenticationStateProvider>());
        builder.Services.AddScoped<HttpClient>(services => services.GetRequiredService<IHttpClientFactory>().CreateClient("VikashERP.Api"));

        // Transitional only: pages are migrated off MudBlazor individually to preserve behavior.
        builder.Services.AddMudServices();
        builder.Services.AddCropper();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IDarkModeService, DarkModeService>();
        builder.Services.AddScoped<IOrganizationBrandingService, OrganizationBrandingService>();
        builder.Services.AddScoped<IFileUploadService, FileUploadService>();
        builder.Services.AddScoped<IUserProfileService, UserProfileService>();
        builder.Services.AddScoped<ICustomerShopService, CustomerShopService>();
        builder.Services.AddScoped<ICategoryService, CategoryService>();
        builder.Services.AddScoped<IProductWebService, ProductWebService>();
        builder.Services.AddScoped<ISupplierWebService, SupplierWebService>();
        builder.Services.AddScoped<IBrokerWebService, BrokerWebService>();
        builder.Services.AddScoped<IPurchaseWebService, PurchaseWebService>();
        builder.Services.AddScoped<IInventoryWebService, InventoryWebService>();
        builder.Services.AddScoped<ISalesWebService, SalesWebService>();
        builder.Services.AddScoped<ICustomerWebService, CustomerWebService>();
        builder.Services.AddScoped<IExpenseWebService, ExpenseWebService>();
        builder.Services.AddScoped<IHolidayWebService, HolidayWebService>();
        builder.Services.AddScoped<ITimezoneService, TimezoneService>();
        builder.Services.AddScoped<ISalaryConfigurationService, SalaryConfigurationService>();
        builder.Services.AddValidatorsFromAssemblyContaining<LoginFormModelValidator>();
    }
}
