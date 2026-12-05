# TGTDPulse

Transport dashboard built with ASP.NET Core MVC on .NET 10.

## Run locally

```powershell
dotnet run --project .\TransportDashboard.csproj
```

The development launch profiles are defined in `Properties\launchSettings.json`.

## Live deployment

The application is published at:

https://tgtdpulse-svav393.azurewebsites.net

Azure infrastructure is defined in `infra/main.bicep` and is deployed to the
`rg-tgtdpulse` resource group in Central India.
