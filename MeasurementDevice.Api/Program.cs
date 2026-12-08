using MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();

var app = builder.Build();

app.MapOpenApi();
app.UseHttpsRedirection();

app.MapInsideTemperatureEndpoints();

app.Run();