using VCC.Web.Components;
using VCC.Web.Modules.Catalog;
using VCC.Web.Modules.Communication;
using VCC.Web.Modules.Content;
using VCC.Web.Modules.Identity;
using VCC.Web.Modules.Sales;
using VCC.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<AuthSession>();
builder.Services.AddScoped<UiState>();
builder.Services.AddSingleton<CatalogSyncBus>();
var apiBase = new Uri(
    builder.Configuration["Api:BaseUrl"]
    ?? throw new InvalidOperationException("Api:BaseUrl missing")
);

builder.Services.AddHttpClient<IdentityApi>(c => c.BaseAddress = apiBase);
builder.Services.AddHttpClient<CatalogApi>(c => c.BaseAddress = apiBase);
builder.Services.AddHttpClient<SalesApi>(c => c.BaseAddress = apiBase);
builder.Services.AddHttpClient<ContentApi>(c => c.BaseAddress = apiBase);
builder.Services.AddHttpClient<CommunicationApi>(c => c.BaseAddress = apiBase);

builder.Services.AddScoped<CartState>();
builder.Services.AddScoped<SiteContentState>();
builder.Services.AddSingleton<CatalogState>();

var app = builder.Build();

// Không tự chuyển HTTP sang HTTPS
//app.UseHttpsRedirection();

VCC.Web.ProductImages.UseProductImages(app);
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();