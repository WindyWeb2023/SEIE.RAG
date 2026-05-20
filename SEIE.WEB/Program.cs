using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using SEIE.WEB.Auth;
using SEIE.WEB.Components;
using SEIE.WEB.Services;

var builder = WebApplication.CreateBuilder(args);

// Desactivar Browser Tools para evitar conflictos de navegación
Environment.SetEnvironmentVariable("DOTNET_BROWSER_TOOLS", "false");

// ── Razor Components con Interactive Server rendering ──────────────────────
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ── Protección de datos para ProtectedSessionStorage ──────────────────────
builder.Services.AddDataProtection();

// ── Autenticación y autorización ───────────────────────────────────────────
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
}).AddCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
});

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();

// Registrar SeieAuthenticationStateProvider como Scoped para que sea
// inyectable tanto como AuthenticationStateProvider como directamente.
builder.Services.AddScoped<SeieAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<SeieAuthenticationStateProvider>());

// ── HttpClient con Bearer token automático ─────────────────────────────────
var apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? "https://localhost:7001";

// AuthApiService no requiere token (login/registro)
builder.Services.AddHttpClient<AuthApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Registrar clientes HTTP con nombre (para config de base address y handlers)
builder.Services.AddHttpClient(nameof(AlumnosApiService),      c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(DocentesApiService),     c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(CursosApiService),       c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(CalificacionesApiService), c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(PensionesApiService),    c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(VentasApiService),       c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(ReportesApiService),     c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(CatalogosApiService),    c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(InscripcionesApiService), c => c.BaseAddress = new Uri(apiBaseUrl));
builder.Services.AddHttpClient(nameof(AsistenciaApiService),   c => c.BaseAddress = new Uri(apiBaseUrl));

// CHATBOT DESHABILITADO - Implementar en versión futura
// builder.Services.AddHttpClient(nameof(ChatbotApiService), c => c.BaseAddress = new Uri(apiBaseUrl));

// Registrar servicios como Scoped con factory que inyecta el Bearer token
// desde el scope correcto del circuito Blazor (resuelve el problema de DI scope
// entre IHttpClientFactory y Blazor Server circuits)
static void AddAuthService<T>(IServiceCollection services, string nombre)
    where T : class
{
    services.AddScoped<T>(sp =>
    {
        var factory = sp.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient(nombre);
        var token = sp.GetRequiredService<SeieAuthenticationStateProvider>().GetToken();
        if (!string.IsNullOrWhiteSpace(token))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return ActivatorUtilities.CreateInstance<T>(sp, client);
    });
}

AddAuthService<AlumnosApiService>(builder.Services,       nameof(AlumnosApiService));
AddAuthService<DocentesApiService>(builder.Services,      nameof(DocentesApiService));
AddAuthService<CursosApiService>(builder.Services,        nameof(CursosApiService));
AddAuthService<CalificacionesApiService>(builder.Services, nameof(CalificacionesApiService));
AddAuthService<PensionesApiService>(builder.Services,     nameof(PensionesApiService));
AddAuthService<VentasApiService>(builder.Services,        nameof(VentasApiService));
AddAuthService<ReportesApiService>(builder.Services,      nameof(ReportesApiService));
AddAuthService<CatalogosApiService>(builder.Services,     nameof(CatalogosApiService));
AddAuthService<InscripcionesApiService>(builder.Services, nameof(InscripcionesApiService));
AddAuthService<AsistenciaApiService>(builder.Services,    nameof(AsistenciaApiService));

// ── Pipeline HTTP ──────────────────────────────────────────────────────────
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    // En desarrollo, configurar para confiar en certificados SSL
    System.Net.ServicePointManager.ServerCertificateValidationCallback += 
        (sender, certificate, chain, sslPolicyErrors) => true;
}

app.UseAuthentication();
app.UseAuthorization();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
