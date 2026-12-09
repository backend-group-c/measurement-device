using MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;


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

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddSingleton<InsideTemperatureService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();
app.MapOpenApi();

app.MapInsideTemperatureEndpoints();

app.Run();