# VikashERP migration audit

Baseline: [master @ 7e407dbb](https://github.com/Rishabhks45/VikashERP/commit/7e407dbbd004a21121322f013ac2dba44d3a6f27). This is a committed-source inventory, not a browser pass or proof of production availability. No production services or database were contacted.

**Counts:** 38 Web page-folder components; 36 routable files and 40 route templates; 25 MAUI page-folder components; 17 API controllers. Route aliases and parameterized route templates count separately. Mobile is inventory-only.

## Project graph and packages

| Project file | Target | Project references | Direct package references (including conditional mobile packages) |
|---|---|---|---|
| `TestUsers/TestUsers.csproj` | net10.0 | VikashERP.Infrastructure.csproj, VikashERP.Domain.csproj, VikashERP.SharedKernel.csproj | Npgsql.EntityFrameworkCore.PostgreSQL 10.0.2 |
| `VikashERP.Mobile/VikashERP.Mobile.csproj` | net10.0-android, $(TargetFrameworks);net10.0-ios;net10.0-maccatalyst, $(TargetFrameworks);net10.0-windows10.0.19041.0 | VikashERP.SharedKernel.csproj | Cropper.Blazor 1.5.1, Microsoft.AspNetCore.Components.Authorization 10.0.9, Microsoft.Extensions.Http 10.0.0, Microsoft.Maui.Controls $(MauiVersion), Microsoft.AspNetCore.Components.WebView.Maui $(MauiVersion), Microsoft.Extensions.Logging.Debug 10.0.0, MudBlazor 9.6.0, Plugin.Fingerprint 3.0.0-beta.1 |
| `VikashERP.Web/VikashERP.Web.csproj` | net10.0 | VikashERP.SharedKernel.csproj | Blazored.FluentValidation 2.2.0, Cropper.Blazor 1.5.1, EPPlus 8.6.0, FluentValidation 12.0.0, FluentValidation.DependencyInjectionExtensions 12.0.0, Microsoft.AspNetCore.Authentication.JwtBearer 10.0.8, MudBlazor 9.5.0 |
| `backend/DbTester/DbTester.csproj` | net10.0 | VikashERP.Infrastructure.csproj | — |
| `backend/PwdGen/PwdGen.csproj` | net10.0 | VikashERP.SharedKernel.csproj, VikashERP.Infrastructure.csproj | — |
| `backend/VikashERP.API/VikashERP.API.csproj` | net10.0 | VikashERP.Application.csproj, VikashERP.Infrastructure.csproj, VikashERP.SharedKernel.csproj | HarfBuzzSharp.NativeAssets.Linux 14.2.0, Microsoft.AspNetCore.Authentication.JwtBearer 10.0.8, Microsoft.AspNetCore.OpenApi 10.0.8, Microsoft.EntityFrameworkCore 10.0.8, Microsoft.EntityFrameworkCore.Design 10.0.8, QuestPDF 2026.6.1, Swashbuckle.AspNetCore 10.2.1 |
| `backend/VikashERP.Application/VikashERP.Application.csproj` | net10.0 | VikashERP.Domain.csproj, VikashERP.SharedKernel.csproj | FluentValidation 12.0.0, MediatR 14.1.0, Microsoft.Extensions.Configuration.Abstractions 10.0.8, Microsoft.Extensions.Options 10.0.8, QuestPDF 2026.6.1 |
| `backend/VikashERP.Domain/VikashERP.Domain.csproj` | net10.0 | VikashERP.SharedKernel.csproj | — |
| `backend/VikashERP.Infrastructure/VikashERP.Infrastructure.csproj` | net10.0 | VikashERP.Application.csproj, VikashERP.SharedKernel.csproj | Npgsql.EntityFrameworkCore.PostgreSQL 10.0.2, System.IdentityModel.Tokens.Jwt 8.19.1 |
| `backend/VikashERP.SharedKernel/VikashERP.SharedKernel.csproj` | net10.0 | — | Microsoft.Extensions.Logging.Abstractions 10.0.8, Microsoft.Extensions.Options 10.0.8, MimeKit 4.17.0, SendGrid 9.29.3 |

Web currently uses Microsoft.NET.Sdk.Web, .NET 10, Interactive Server, MudBlazor, FluentValidation, Blazored.FluentValidation, Cropper.Blazor and EPPlus. The intended browser dependency is SharedKernel, not API, Infrastructure, Domain or MAUI. Keep the API/CQRS/MediatR/EF/PostgreSQL graph and existing database entities/migrations intact.

## Web page and route inventory

Services below are directly injected into the Razor component; services acquired indirectly, child dialogs, base classes or code-behind are not implied by an empty cell.

| Razor file under Components/Pages | Routes | Direct injections | Mud tags |
|---|---|---|---|
| `AddEditProduct.razor` | `/products/add`, `/products/edit/{Id:guid}` | IProductWebService, ICategoryService, ISnackbar, IFileUploadService, NavigationManager | MudButton, MudFileUpload, MudIcon, MudIconButton, MudImage, MudNumericField, MudProgressCircular, MudSelect, MudSelectItem, MudSwitch, MudText, MudTextField |
| `Admin/AnalyticsDashboard.razor` | `/`, `/analytics` | — | MudIcon |
| `Admin/BrokerPayments.razor` | `/broker-payments` | IBrokerWebService, INotificationService, IJSRuntime | MudAlert, MudAutocomplete, MudButton, MudDataGrid, MudDatePicker, MudDateRangePicker, MudGrid, MudIcon, MudItem, MudNumericField, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudText, MudTextField |
| `Admin/DailyRevenue.razor` | `/audit` | ISalesWebService, ICustomerWebService, INotificationService, IJSRuntime, AuthenticationStateProvider | MudButton, MudDatePicker, MudIcon, MudMenu, MudMenuItem, MudNumericField, MudOverlay, MudPaper, MudProgressCircular, MudStack, MudTable, MudTableSortLabel, MudTd, MudText, MudTextField, MudTh |
| `Admin/EmailTemplates.razor` | `/admin/email-templates`, `/notification-templates` | IHttpClientFactory, INotificationService, IConfiguration, IJSRuntime | MudAlert, MudButton, MudChip, MudGrid, MudIcon, MudIconButton, MudItem, MudPaper, MudProgressCircular, MudSelect, MudSelectItem, MudSpacer, MudStack, MudSwitch, MudTable, MudTableSortLabel, MudTd, MudText, MudTextField, MudTh, MudTooltip |
| `Admin/Expenses.razor` | `/expenses` | IExpenseWebService, INotificationService, IJSRuntime | MudAutocomplete, MudButton, MudDataGrid, MudDatePicker, MudDateRangePicker, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudText, MudTextField |
| `Admin/Holidays.razor` | `/admin/holidays` | IHolidayWebService, INotificationService, IJSRuntime | MudButton, MudDatePicker, MudGrid, MudIcon, MudIconButton, MudItem, MudSelect, MudSelectItem, MudSpacer, MudStack, MudSwitch, MudText, MudTextField |
| `Admin/QuickPayments.razor` | `/quick-payments` | ICustomerWebService, INotificationService, IJSRuntime | MudAlert, MudAutocomplete, MudButton, MudDataGrid, MudDatePicker, MudDateRangePicker, MudGrid, MudIcon, MudItem, MudNumericField, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudText, MudTextField |
| `Admin/SalaryConfiguration.razor` | `/admin/salary-config` | ISalaryConfigurationService, ISnackbar, IDialogService | MudButton, MudDataGrid, MudDataGridPager, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudSwitch, MudText, MudTextField |
| `Admin/StaffAccounts.razor` | `/admin/staff` | IHttpClientFactory, INotificationService, IJSRuntime | MudButton, MudDataGrid, MudGrid, MudIcon, MudIconButton, MudItem, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudSwitch, MudText, MudTextField |
| `Admin/SystemSettings.razor` | `/admin/system` | IHttpClientFactory, INotificationService, IOrganizationBrandingService, IFileUploadService, ITimezoneService | MudText |
| `Auth/ForgotPassword.razor` | `/forgot-password` | IAuthService | MudAlert, MudButton, MudProgressCircular, MudText, MudTextField |
| `Auth/Login.razor` | `/login` | IAuthService, NavigationManager, AuthenticationStateProvider | MudAlert, MudButton, MudCheckBox, MudText, MudTextField |
| `Auth/ResetPassword.razor` | `/reset-password` | IAuthService | MudAlert, MudButton, MudProgressCircular, MudText, MudTextField |
| `BrokerLedger.razor` | `/broker-ledger` | IBrokerWebService, IOrganizationBrandingService, IJSRuntime, ISnackbar | MudAlert, MudAutocomplete, MudButton, MudDateRangePicker, MudGrid, MudIcon, MudItem, MudPaper, MudProgressCircular, MudStack, MudText |
| `Brokers.razor` | `/brokers` | IBrokerWebService, ISnackbar, IDialogService | MudButton, MudChip, MudDataGrid, MudDataGridPager, MudForm, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudSpacer, MudStack, MudText, MudTextField |
| `Categories.razor` | `/categories` | ICategoryService, ISnackbar | MudDataGrid, MudIcon, MudIconButton, MudProgressCircular, MudSwitch, MudText, MudTextField |
| `Counter.razor` | `/counter` | — | MudText |
| `CustomerDashboard.razor` | `/customer-dashboard` | IDarkModeService, IProductWebService, ISnackbar, NavigationManager | MudDrawer, MudIcon |
| `EmployeeDashboard.razor` | `/employee-dashboard` | ISnackbar, IDialogService | MudButton, MudChip, MudDatePicker, MudDialog, MudGrid, MudIcon, MudIconButton, MudItem, MudPaper, MudProgressLinear, MudSelect, MudSelectItem, MudStack, MudTable, MudTd, MudText, MudTextField, MudTh |
| `EntityProfiles.razor` | `/profiles`, `/customers` | IHttpClientFactory, INotificationService, IJSRuntime | MudButton, MudDataGrid, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudSelect, MudSelectItem, MudSpacer, MudStack, MudText, MudTextField |
| `Error.razor` | `/Error` | — | MudText |
| `Inventory/GodownDashboard.razor` | `/godown-dashboard` | IInventoryWebService, ISnackbar | MudButton, MudContainer, MudGrid, MudIcon, MudItem, MudPaper, MudProgressCircular, MudSelect, MudSelectItem, MudTabPanel, MudTable, MudTablePager, MudTableSortLabel, MudTabs, MudTd, MudText, MudTextField, MudTh |
| `Inventory/MaterialCatalog.razor` | `/material-catalog` | IProductWebService, ISnackbar, NavigationManager | MudDrawer, MudIcon |
| `Inventory/PurchaseEntryForm.razor` | `/purchases/new` | IPurchaseWebService, ISupplierWebService, IProductWebService, NavigationManager, INotificationService | MudButton, MudChip, MudDatePicker, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudProgressCircular, MudSelect, MudSelectItem, MudTextField |
| `Inventory/PurchaseEntryView.razor` | `/purchases/view/{Id:guid}` | IPurchaseWebService, NavigationManager, INotificationService | MudAlert, MudButton, MudCard, MudCardContent, MudCardHeader, MudChip, MudContainer, MudDivider, MudGrid, MudIcon, MudItem, MudProgressCircular, MudTable, MudTd, MudText, MudTh |
| `Inventory/Purchases.razor` | `/purchases` | IPurchaseWebService, NavigationManager, INotificationService | MudIcon, MudIconButton, MudProgressCircular |
| `Inventory/RateMaster.razor` | `/rate-master` | IProductWebService, ISnackbar, IDialogService | MudButton, MudChip, MudContainer, MudDataGrid, MudDataGridPager, MudIcon, MudNumericField, MudProgressLinear, MudSpacer, MudText, MudTextField |
| `Ledger.razor` | `/ledger` | ICustomerWebService, IOrganizationBrandingService, IJSRuntime, ISnackbar | MudAlert, MudAutocomplete, MudButton, MudGrid, MudIcon, MudItem, MudPaper, MudProgressCircular, MudSelect, MudSelectItem, MudStack, MudText |
| `ManagerDashboard.razor` | Non-routable component | ISnackbar | MudButton, MudChip, MudGrid, MudIcon, MudItem, MudPaper, MudProgressLinear, MudStack, MudTable, MudTd, MudText, MudTh |
| `NotFound.razor` | `/not-found` | — | MudText |
| `Products.razor` | `/products` | IProductWebService, ISnackbar, NavigationManager | MudDataGrid, MudDataGridPager, MudIcon, MudIconButton, MudText, MudTextField |
| `Profile.razor` | `/profile` | AuthenticationStateProvider, INotificationService, IUserProfileService, ICustomerShopService, IHttpClientFactory | MudAlert, MudButton, MudGrid, MudIcon, MudIconButton, MudItem, MudProgressCircular, MudSelect, MudSelectItem, MudSwitch, MudTabPanel, MudTabs, MudText, MudTextField |
| `Sales/CreateSalesInvoice.razor` | `/sales/create` | ISalesWebService, ICustomerWebService, IProductWebService, ITimezoneService, NavigationManager, MudBlazor.ISnackbar, MudBlazor.IDialogService | MudAvatar, MudButton, MudDatePicker, MudDivider, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudProgressCircular, MudSelect, MudSelectItem, MudSpacer, MudSwitch, MudTextField |
| `Sales/PrintSalesInvoice.razor` | `/sales/print/{Id:guid}` | ISalesWebService, IJSRuntime, NavigationManager, ISnackbar | MudProgressCircular, MudText |
| `Sales/SalesInvoiceList.razor` | `/sales` | ISalesWebService, VikashERP.Web.Services.ICustomerWebService, VikashERP.Web.Services.Interfaces.ITimezoneService, IDialogService, NavigationManager, IJSRuntime | MudButton, MudDataGrid, MudDataGridPager, MudDateRangePicker, MudGrid, MudIcon, MudIconButton, MudItem, MudPaper, MudSelect, MudSelectItem, MudStack, MudText, MudTextField |
| `SuperAdminDashboard.razor` | Non-routable component | — | MudButton, MudChip, MudGrid, MudIcon, MudItem, MudPaper, MudProgressLinear, MudStack, MudTable, MudTd, MudText, MudTh |
| `Suppliers.razor` | `/suppliers` | ISupplierWebService, ISnackbar, IDialogService | MudButton, MudDataGrid, MudDataGridPager, MudDialog, MudGrid, MudIcon, MudIconButton, MudItem, MudNumericField, MudPaper, MudProgressCircular, MudStack, MudText, MudTextField, MudTooltip |

## Shared component and dependency map

| Component | Responsibility / migration compatibility |
|---|---|
| `App.razor` | HTML shell, CSS and JS assets, Interactive Server root; replace with static index and WASM root. |
| `AppProviders.razor` | Startup/UI provider aggregation; replace Mud providers with custom notifications and modal host. |
| `Routes.razor` | Role-aware route rendering and layouts; preserve existing restrictions and fallbacks. |
| `RedirectToLogin.razor` | Unauthorized navigation; preserve return navigation without requiring the Web account controller. |
| `Layout/MainLayout.razor` | Shell and Mud layout; migrate preserving branding and current state. |
| `Layout/NavMenu.razor` | Nested navigation, active routes and role visibility; preserve current role aliases. |
| `Layout/AuthLayout.razor` | Authentication shell; keyboard and narrow-width verification needed. |
| `Layout/BlankLayout.razor` | Print/minimal shell; retain independently of the ERP chrome. |
| `Layout/ReconnectModal.razor` | Interactive Server circuit reconnect only; drop when SignalR circuits are removed. |
| `Shared/ConfirmationModal.razor` | Preserve confirmed versus cancelled state, compose into accessible modal. |
| `Shared/PageLoader.razor` | Current shared loader; supplement with shape-matched page skeletons. |
| `_Imports.razor` | Central component/framework/Mud imports; remove legacy Web-only Mud import. |

## MudBlazor inventory

Direct JSX-like Razor tag counts below count **dependent files**, not individual render instances. Audit code-behind and style selectors separately from tag replacement.

| MudBlazor Razor tag | Dependent Razor files |
|---|---:|
| `MudAlert` | 10 |
| `MudAppBar` | 1 |
| `MudAutocomplete` | 5 |
| `MudAvatar` | 2 |
| `MudButton` | 28 |
| `MudCard` | 1 |
| `MudCardContent` | 1 |
| `MudCardHeader` | 1 |
| `MudCheckBox` | 1 |
| `MudChip` | 8 |
| `MudContainer` | 4 |
| `MudDataGrid` | 12 |
| `MudDataGridPager` | 6 |
| `MudDatePicker` | 8 |
| `MudDateRangePicker` | 5 |
| `MudDialog` | 2 |
| `MudDialogProvider` | 1 |
| `MudDivider` | 3 |
| `MudDrawer` | 3 |
| `MudFileUpload` | 1 |
| `MudForm` | 1 |
| `MudGrid` | 21 |
| `MudHidden` | 1 |
| `MudIcon` | 33 |
| `MudIconButton` | 19 |
| `MudImage` | 1 |
| `MudItem` | 21 |
| `MudLayout` | 1 |
| `MudMainContent` | 1 |
| `MudMenu` | 2 |
| `MudMenuItem` | 2 |
| `MudNavGroup` | 1 |
| `MudNavLink` | 1 |
| `MudNavMenu` | 1 |
| `MudNumericField` | 12 |
| `MudOverlay` | 1 |
| `MudPaper` | 19 |
| `MudPopoverProvider` | 1 |
| `MudProgressCircular` | 17 |
| `MudProgressLinear` | 4 |
| `MudSelect` | 16 |
| `MudSelectItem` | 16 |
| `MudSnackbarProvider` | 1 |
| `MudSpacer` | 12 |
| `MudStack` | 17 |
| `MudSwitch` | 8 |
| `MudTabPanel` | 2 |
| `MudTable` | 7 |
| `MudTablePager` | 1 |
| `MudTableSortLabel` | 3 |
| `MudTabs` | 2 |
| `MudTd` | 7 |
| `MudText` | 34 |
| `MudTextField` | 24 |
| `MudTh` | 7 |
| `MudThemeProvider` | 1 |
| `MudTooltip` | 2 |

Non-markup dependencies: Web package registration and `AddMudServices`, theme class `VikashTheme`, snackbar/dialog service and options, chart/series and picker types, validation/form references, static `_content/MudBlazor` CSS/JS, and legacy/scoped styles. Remove these only from Web. Check template substitutions for generic context, selection, validation, focus, clipboard/download and typed callbacks; a matching rendered layout is not sufficient.

## API endpoints and Web caller map

Source-derived HTTP attributes are listed below. Controller prefixes are expanded; method templates remain documented (including constraints). This does not assert authorization parity or successful calls in a deployed environment.

| API controller | Method/path | Principal Web consumers |
|---|---|---|
| Auth | `POST /api/Auth/login`<br>`POST /api/Auth/refresh-token`<br>`POST /api/Auth/forgot-password`<br>`POST /api/Auth/reset-password` | AuthService, Login, ForgotPassword, ResetPassword |
| Brokers | `GET /api/Brokers`<br>`GET /api/Brokers/{id:guid}`<br>`POST /api/Brokers`<br>`PUT /api/Brokers/{id:guid}`<br>`DELETE /api/Brokers/{id:guid}`<br>`POST /api/Brokers/transactions`<br>`GET /api/Brokers/transactions/recent`<br>`GET /api/Brokers/{id:guid}/ledger` | BrokerWebService, Brokers, BrokerLedger, BrokerPayments |
| Categories | `GET /api/categories`<br>`GET /api/categories/{id:guid}`<br>`POST /api/categories`<br>`PUT /api/categories/{id:guid}`<br>`DELETE /api/categories/{id:guid}` | CategoryService, Categories, product editor/filter |
| Customers | `GET /api/customers`<br>`GET /api/customers/me`<br>`PUT /api/customers/me`<br>`GET /api/customers/{id:guid}`<br>`POST /api/customers`<br>`PUT /api/customers/{id:guid}`<br>`DELETE /api/customers/{id:guid}`<br>`POST /api/customers/payments`<br>`GET /api/customers/payments/recent`<br>`GET /api/customers/{id:guid}/ledger`<br>`GET /api/customers/{id:guid}/ledger/pdf` | CustomerWebService, CustomerShopService, EntityProfiles, CustomerDashboard, Ledger, QuickPayments |
| EmailTemplates | `GET /api/email-templates`<br>`GET /api/email-templates/{id:guid}`<br>`POST /api/email-templates`<br>`PUT /api/email-templates/{id:guid}`<br>`DELETE /api/email-templates/{id:guid}`<br>`POST /api/email-templates/preview`<br>`POST /api/email-templates/send-test` | EmailTemplates |
| Expenses | `GET /api/Expenses`<br>`GET /api/Expenses/{id:guid}`<br>`POST /api/Expenses`<br>`PUT /api/Expenses/{id:guid}`<br>`DELETE /api/Expenses/{id:guid}` | ExpenseWebService, Expenses, DailyRevenue |
| Holidays | `GET /api/Holidays`<br>`GET /api/Holidays/{id:guid}`<br>`POST /api/Holidays`<br>`PUT /api/Holidays/{id:guid}`<br>`DELETE /api/Holidays/{id:guid}` | HolidayWebService, Holidays, staff pages where applicable |
| Inventory | `GET /api/Inventory/stock` | InventoryWebService, GodownDashboard, MaterialCatalog, RateMaster |
| Organization | `GET /api/organization/public`<br>`GET /api/organization`<br>`PUT /api/organization` | OrganizationBrandingService, SystemSettings, printable documents |
| Products | `GET /api/Products`<br>`GET /api/Products/with-variants`<br>`GET /api/Products/{id}`<br>`POST /api/Products`<br>`PUT /api/Products/{id}`<br>`DELETE /api/Products/{id}` | ProductWebService, Products, AddEditProduct, CustomerDashboard |
| Purchases | `GET /api/Purchases`<br>`GET /api/Purchases/{id}`<br>`POST /api/Purchases`<br>`POST /api/Purchases/{id}/approve` | PurchaseWebService, Purchases, PurchaseEntryForm, PurchaseEntryView |
| SalaryConfiguration | `GET /api/salary-configuration`<br>`POST /api/salary-configuration`<br>`PUT /api/salary-configuration/{id:guid}`<br>`DELETE /api/salary-configuration/{id:guid}`<br>`GET /api/salary-configuration/users-by-role/{roleName}` | SalaryConfigurationService, SalaryConfiguration |
| Sales | `GET /api/sales`<br>`GET /api/sales/{id:guid}`<br>`GET /api/sales/{id:guid}/pdf`<br>`POST /api/sales`<br>`PUT /api/sales/{id:guid}`<br>`POST /api/sales/{id:guid}/approve`<br>`PUT /api/sales/{id:guid}/payment` | SalesWebService, SalesInvoiceList, CreateSalesInvoice, PrintSalesInvoice, financial views |
| Suppliers | `GET /api/Suppliers`<br>`GET /api/Suppliers/{id:guid}`<br>`POST /api/Suppliers`<br>`PUT /api/Suppliers/{id:guid}`<br>`DELETE /api/Suppliers/{id:guid}` | SupplierWebService, Suppliers, purchase workflows |
| Timezones | `GET /api/Timezones/active` | TimezoneService, SystemSettings |
| Upload | `POST /api/Upload/product-image`<br>`POST /api/Upload/file` | Existing API upload integration paths; migrate equivalent Web multipart callers |
| Users | `GET /api/users`<br>`POST /api/users`<br>`GET /api/users/{id:guid}`<br>`PUT /api/users/{id:guid}`<br>`DELETE /api/users/{id:guid}` | UserProfileService, StaffAccounts, Profile |

Inventory contains **84 HTTP method attributes**. Preserve routes, HTTP methods, role claims, input/output DTOs, content types and error response semantics. Do not substitute fake responses for unsupported views.

## Workflow parity and migration risks

- **Authentication:** API login/refresh/forgot/reset already exist. The Web AccountController signs in/out with a server cookie and JwtTokenHandler depends on HttpContext. Browser auth must rehydrate on refresh, preserve remember-me/role handling as closely as technically possible, constrain bearer requests to the configured API, keep existing refresh behavior, and document the loss of the server cookie/circuit model. Do not change backend token policies.
- **Static hosting / CORS:** Existing API policy AllowBlazorApp is an explicit set of localhost origins. Add configuration for approved frontend origins only as needed; preserve prior origins and API middleware. Host requires static SPA fallback for direct paths and no frontend server sign-in/logout endpoints.
- **Inventory and images:** Preserve product and variant filters, category, material catalogue, rate and stock/godown workflows. Web FileUploadService uses IWebHostEnvironment and writes beneath WebRootPath, which cannot run in browser. Use existing API multipart endpoints and validate path/filename persistence, crop, preview, limits and existing image URLs. Do not assume browser can remove physical files or establish writable shared Web storage.
- **Purchase and sales:** Preserve checkout-like multi-row invoice and purchase editor behavior, prepopulation, approvals, drafts and payment updates wherever baseline supports them. Compare baseline and WASM KG/PCS handling, rates, GST, freight, loading, rounding, cash/bank/credit totals, stock movements and outstanding balances with controlled data.
- **Ledger and finance:** Preserve customer/supplier/broker lists, ledger entries, transactions, broker commissions, exports and outstanding. Daily Revenue calculation and export must remain parity-tested rather than simplified. Validate isolated end-to-end persistence and exact totals, not merely totals widgets.
- **PDF/printing/exports:** Invoice and customer-ledger PDF come from API; broker statement uses browser DOM helper; invoice print opens a browser PDF view; Daily Revenue builds XLSX with EPPlus on the Web server today. Verify actual artifact MIME, filename, content and download/print; benchmark XLSX on WASM and confirm EPPlus licensing is appropriate for this use rather than silently disabling it.
- **Staff and settings:** Preserve role-based staff navigation, staff accounts, holiday and salary settings, user profile/media, organization/system/timezone and email templates. Use isolated fixtures for writes; no live email when verifying template screens.
- **Validation and async lifecycle:** 14 dedicated Web FluentValidation files; preserve existing validator behavior and DTO/model parsing. Replace Mud field/state contracts deliberately. Debounce reference search, cancellation and loading cleanup; never retry financial mutations automatically.
- **Design and browser assets:** Preserve the functional affordances of scoped/app styles and existing image/cropper/PDF JS; replace obsolete style layers after visual/keyboard verification. Compile pinned Tailwind locally with explicit source scanning; do not use Tailwind CDN. Validate CSS and static WASM paths in Release publish.
- **Unavailable or demo baselines:** Counter is a routable template/demo; ManagerDashboard and SuperAdminDashboard are page-folder components with no route; do not invent routable/API-backed claims from a file name. ManagerDashboard contains an inline approval sample list and does not establish a real approvals feed. Do not invent separate attendance/payroll routes merely because domain types exist. Document absent supporting endpoints/routes as separate development requirements.
- **Scope boundary:** Do not change existing business formulas, schema, production data, backend authentication/security policies, or MAUI. Any API infrastructure change should be limited to necessary support such as approved-origin CORS.

## Implementation sequence and acceptance gates

1. Pin master and create the specified feature branch; keep baseline, toolchain and pre-existing build gaps in the QA report.
1. Separate browser-safe service and DTO dependencies; implement static bootstrap, routing, approved API origin, auth migration and layout before changing financial screens.
1. Replace Mud controls and providers with reusable Tailwind controls. Migrate in vertical slices: auth/shell; inventory and catalog; purchase and sales; customer/supplier/broker and finance; staff/settings. Preserve route aliases.
1. After each slice, verify behavior against the real API against an isolated database. Covers read/write, validation, search, filter, sort, paging, protected navigation, unauthorized states, responsive sizes, file artifacts and financial persistence where applicable.
1. Run Web build and Release publish, verify compiled static assets and direct-entry routes, scan Web for Mud and server hosting usages, compare backend/MAUI diff, then report PASS/FAIL/BLOCKED/NOT RUN per function. Track business issues separately; never represent untested flows as complete.
