using Platform.Discovery.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDiscovery(builder.Configuration);

var app = builder.Build();
app.MapDiscoveryEndpoints();
app.Run();

public partial class Program;
