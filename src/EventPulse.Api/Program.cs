using System.Text.Json.Serialization;
using EventPulse.Api.Extensions;
using EventPulse.Application;
using EventPulse.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddSecurityModule(builder.Configuration)
    .AddCatalogModule()
    .AddTicketingModule();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

await app.RunAsync();

public partial class Program;
