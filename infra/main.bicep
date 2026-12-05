targetScope = 'resourceGroup'

@description('Globally unique Azure App Service name.')
param appName string

@description('App Service plan name.')
param planName string

@description('Azure region for the application.')
param location string = resourceGroup().location

// A Free App Service plan keeps this first deployment cost-controlled.
// The plan can be upgraded independently if production traffic requires it.
resource appServicePlan 'Microsoft.Web/serverfarms@2026-08-01' = {
  name: planName
  location: location
  kind: 'app'
  sku: {
	name: 'F1'
	tier: 'Free'
	size: 'F1'
	family: 'F'
	capacity: 1
  }
  properties: {
	reserved: false
  }
}

// Windows App Service runs the framework-dependent .NET publish output and
// provides a managed HTTPS endpoint at the generated default host name.
resource webApp 'Microsoft.Web/sites@2026-08-01' = {
  name: appName
  location: location
  kind: 'app'
  properties: {
	serverFarmId: appServicePlan.id
	httpsOnly: true
	siteConfig: {
	  netFrameworkVersion: 'v10.0'
	  alwaysOn: false
	  http20Enabled: true
	  minTlsVersion: '1.2'
	  ftpsState: 'Disabled'
	  appSettings: [
		{
		  name: 'ASPNETCORE_ENVIRONMENT'
		  value: 'Production'
		}
	  ]
	}
  }
}

output appName string = webApp.name
output defaultHostName string = webApp.properties.defaultHostName
output resourceGroupName string = resourceGroup().name
