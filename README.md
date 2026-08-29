# ProductionCalc — Oil & Gas Production Calculator and Forecast

An MVP desktop application for oil & gas production calculations, monitoring, automated reporting, and ML-based short-term forecasting. Built with C#, WPF, and .NET 8.

Repository layout
- ProductionCalc.Desktop — WPF desktop application (net8.0-windows)
- ProductionCalc.Core — core models and services (net8.0)
- ProductionCalc.ML — ML model assets and inference helpers (net8.0)

Quick start
1. Install .NET 8 SDK (or newer).
2. Restore and build: `dotnet restore` && `dotnet build`
3. Run the desktop app from the solution root:
   `dotnet run --project ProductionCalc.Desktop\\ProductionCalc.Desk.csproj`

Notes
- The ML project includes a trained model under ProductionCalc.ML/TrainedModels.
- Data CSV shipped in ProductionCalc.Desktop/Data is copied to output on build.

License
Add a LICENSE file to declare licensing before public publishing.

Local workspace path: C:\Dev\ProductionCalc_ExcelChart
