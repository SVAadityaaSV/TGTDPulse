# TGTDPulse

Transport dashboard built with ASP.NET Core MVC on .NET 10.

## Run locally

```powershell
dotnet run --project .\TransportDashboard.csproj
```

The development launch profiles are defined in `Properties\launchSettings.json`.

## Deployment status

The Azure deployment has been retired. The `rg-tgtdpulse` resource group and
its App Service resources were removed after review.

Azure infrastructure remains defined in `infra/main.bicep` for a future
redeployment.
