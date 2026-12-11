# Measurement Device API

## Project Overview

This project is a sensor measurement system developed using ASP.NET Core. It receives environmental measurement data through the Climate Relay and provides REST API endpoints to access the latest measurements.

The project contains three measurement modules:

- **Outdoor Temperature** – Handles temperature measurements collected from outside.
- **Indoor Temperature** – Handles temperature measurements collected from inside.
- **Indoor Humidity** – Handles humidity measurements collected from inside.

The purpose of the project is to collect, validate, store and display sensor measurements in one central application.

## Architecture

The system follows a centralized architecture where sensor data is received through an MQTT broker and forwarded by the Climate Relay to the ASP.NET Core REST API.

The API handles three measurement modules: Outdoor Temperature, Indoor Temperature and Indoor Humidity. The dashboard displays the measurements received from these modules.


```text
Data Sources
     |
     v
 MQTT Broker
     |
     v
 Climate Relay
     |
     v
 ASP.NET Core REST API
     |
     +-- Outdoor Temperature Module
     |
     +-- Indoor Temperature Module
     |
     +-- Indoor Humidity Module
     |
     v
 Dashboard
```


## Technologies Used
C#
ASP.net core
MQTT
Climate Relay
HTML
CSS
JavaScript
Visual Studio
Git
Git Hub

## Project Structure
```text
MeasurementDevice/
├── MeasurementDevice.Api/
│   ├── Modules/
│   │   ├── OutsideTemperatureModule/
│   │   │   ├── Models/
│   │   │   ├── Services/
│   │   │   ├── Repositories/
│   │   │   └── Endpoints/
│   │   ├── InsideTemperatureModule/
│   │   │   ├── Models/
│   │   │   ├── Services/
│   │   │   ├── Repositories/
│   │   │   └── Endpoints/
│   │   └── IndoorHumidityModule/
│   │       ├── Models/
│   │       ├── Services/
│   │       ├── Repositories/
│   │       └── Endpoints/
│   ├── wwwroot/
│   │   ├── index.html
│   │   └── index.css
│   ├── Program.cs
│   └── appsettings.json
├── .gitignore
├── README.md
└── measurement-device.slnx
```

## Measurement Modules

### 1. Outdoor Temperature Module

This module handles temperature measurements collected from outdoor sensors.
Its responsibilities include:
- Receiving outdoor temperature measurements.
- Validating incoming measurement data.
- Storing the latest valid measurement.
- Providing an API endpoint to retrieve the latest outdoor temperature and timestamp.

### 2. Indoor Temperature Module

This module handles temperature measurements collected from indoor sensors.
Its responsibilities include:
- Receiving indoor temperature measurements.
- Validating incoming measurement data.
- Storing the latest valid measurement.
- Providing an API endpoint to retrieve the latest indoor temperature and timestamp.

### 3. Indoor Humidity Module

This module handles humidity measurements collected from indoor sensors.
Its responsibilities include:
- Receiving indoor humidity measurements.
- Validating incoming measurement data.
- Storing the latest valid measurement.
- Providing an API endpoint to retrieve the latest indoor humidity and timestamp.

## Dashboard

The project includes a web dashboard for displaying environmental measurements.
The dashboard is intended to:
- Display outdoor temperature.
- Display indoor temperature.
- Display indoor humidity.
- Show the timestamp of the latest measurements.
- Refresh measurement data automatically.
- Provide feedback when measurements are unavailable or the API cannot be reached.

## How to Run the Project
Follow the steps below to start the ASP.NET application, launch the three climate measurement services, and view the results in the browser.

Step 1: Start the ASP.NET Application

Open the ASP.NET project in Visual Studio.

Start the application by clicking Run (▶) or pressing F5.

Wait until the application has started successfully and is listening at:

https://localhost:7060

Step 2: Start the Climate Relay Processes

Open three separate terminals (PowerShell or Command Prompt).

Make sure each terminal is opened in the directory containing ClimateRelay.exe.

Run one command in each terminal:

Terminal 1 – Outside Temperature

.\ClimateRelay.exe -type outside-temp -url "https://localhost:7060/api/measurements/outside/temperature"

Terminal 2 – Inside Temperature

.\ClimateRelay.exe -type inside-temp -url "https://localhost:7060/api/measurements/inside/temperature"

Terminal 3 – Indoor Humidity

.\ClimateRelay.exe -type inside-humidity -url "https://localhost:7060/api/indoor-humidity"

Keep all three terminals running while the application is collecting and displaying measurements.

Step 3: Open the Dashboard

Open your web browser.

Navigate to:

https://localhost:7060/

The climate monitoring dashboard should display the following three measurements:

Outside Temperature

Inside Temperature

Indoor Humidity

Expected Result

All three measurements should be displayed on the dashboard and updated as new data is received from the Climate Relay processes.

Important: Start the ASP.NET application before launching the three relay processes. Keep the application and all three terminals running to ensure continuous data collection.

## Testing

Testing was completed for all modules in accordance with the validation rules provided in the Student Portal.

## Contributors
This project was developed collaboratively, with team members responsible for individual measurement modules and their integration into the shared application.
