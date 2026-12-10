
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Endpoints;
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();

builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

builder.Services.AddSingleton<IndoorHumidityRepository>();
builder.Services.AddSingleton<IndoorHumidityService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();

app.MapIndoorHumidityEndpoints();

app.Run();