using Hr.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("HrDb");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddHrInfrastructure(connectionString);
}

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();

public partial class Program;
