using InsuranceFast.ContratacaoService.API.Configurations;
using InsuranceFast.Messaging;
using InsuranceFast.Shared.Exception;
using InsuranceFast.Shared.Filters;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddMvcConfig();
builder.Services.AddDependencyInjectionConfig(builder.Configuration);
builder.Services.AddRabbitMq(builder.Configuration);
builder.Services.AddControllers(options => options.Filters.Add<ValidationActionFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddLogging();

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .Enrich.FromLogContext()
        .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [{SourceContext}]{NewLine}{Message:lj}{NewLine}{Exception}");
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseExceptionHandler();
app.AddDatabaseMigrationConfig();

await app.AddRabbitMqTopologyAsync();

app.Run();

public partial class Program { }