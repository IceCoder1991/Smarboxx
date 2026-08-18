using Smartboxx.Platform;
using Smartboxx.Modules.ApiIntelligence;
using Smartboxx.Modules.ContactCentre;
using Smartboxx.Modules.Documents;
using Smartboxx.Modules.SoftwareDelivery;
using Smartboxx.Modules.Testing;
using Smartboxx.Modules.Value;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IModule, DocumentsModule>();
builder.Services.AddSingleton<IModule, ContactCentreModule>();
builder.Services.AddSingleton<IModule, SoftwareDeliveryModule>();
builder.Services.AddSingleton<IModule, TestingModule>();
builder.Services.AddSingleton<IModule, ApiIntelligenceModule>();
builder.Services.AddSingleton<IModule, ValueModule>();

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapGet("/api/modules", (IEnumerable<IModule> modules) => modules.Select(module => module.Name));
app.Run();

public partial class Program;
