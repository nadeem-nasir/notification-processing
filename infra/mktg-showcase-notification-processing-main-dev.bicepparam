using 'mktg-showcase-notification-processing-main.bicep'

@description('This is a prefix used to identify the environment where the resources will be deployed.')
param environmentNamePrefix = 'pdev'

@description('This is a prefix used to identify the instance of the CRM (customer relationship management) application.')
param ProjectOrApplicationNamePrefix = 'test01'

@description('This is a prefix used to identify the CRM (customer relationship management) application.')
param ProjectOrApplicationInstanceNamePrefix = '02'

@description('This is the runtime environment for the function app.')
param functionWorkerRuntime = 'dotnet-isolated'

@description('This is the name of the function app responsible for generating PDFs from HTML.')
param FunctionAppName = 'notification-processing'

@description('This is the operating system for the function app hosting plan.')
param functionPlanOS = 'Linux'

@description('UserId to assign role on azure service bus. assign AzureServicBusDataOwner role to this user')
param userobjectId = '0a72ef1e-b810-44f0-81bb-1cce3951949e'
