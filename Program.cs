using GreenLawnCare.Components;
using GreenLawnCare.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor components with interactive server rendering
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// In-memory data store for the demo (shared by all pages)
builder.Services.AddSingleton<LawnCareService>();

var app = builder.Build();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
