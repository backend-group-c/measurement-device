using MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;


using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddScoped<OutdoorTemperatureService>();
builder.Services.AddSingleton<OutsideTemperatureRepository>();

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
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();
app.MapOpenApi();

app.MapInsideTemperatureEndpoints();
// Register the outdoor temperature endpoints
app.MapOutsideTemperatureEndpoints();

app.Run();
