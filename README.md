# Title
- Azure Functions Isolated Model with .NET 8.0: Sending and Receiving Messages to Service Bus using Identity-based Connection
# Introduction 
- This case study shows how to send and receive messages using Azure Function App with .NET 8.0 Isolated Model and Azure Service Bus with Identity-based Connection. 
- It also shows how to setup role assignment using Azure Bicep and how to generate fake data using bogus library.
- It also demonstrates some of the features , such as global using, primary constructors, extension methods, and dependency injection. 
- It also shows how to automate and streamline your development and deployment process using infrastructure as code and CI/CD as code.
- It also shows how to send or recive messages using input and output bindings and service bus client.
# Preqrequisites
- Azure subscription
- Azure service bus resource with topic and queue and subscriptions and SystemAssigned identity
- visual studio 2022 and visual studio user must have permission on azure service bus to test locally
- Function App must have permission on azure service bus with SystemAssigned identity 
- Azure storage account
- Visual Studio or Visual Studio Code
- .NET 8.0
- Azure Functions Core Tools v4.x
# To run the application locally
- Clone the repository
- Open the solution in Visual Studio or Visual Studio Code
- Build the solution and wait for the NuGet packages to be restored
- Rename template.settings.json to local.settings.json
- Update the values in local.settings.json
- Visual studio user must have permission on azure service bus to test locally
- When running locally, it will use the visual studio user identity to connect to the service bus
- Run the application
- SendNotifications and SendNotificationsToQueueUsingServiceBusOutput functions will send messages to the service bus
- ReceiveEmailNotifications,ReceiveSmsNotifications and ReceivePushNotifications functions will receive messages from the service bus using filters
- Bicep template deploy all the required resources and also set the required configurations. so it is easy to deploy the infrastructure and test the application
# Deploying Azure Function Apps using Azure DevOps
- Azure subscription
- Deploy infrastructure using Azure Bicep temnplate from infra folder
- Create a new project in Azure DevOps or GitHub
- Create a new service connection in Azure DevOps or GitHub
- Create variables group in Azure DevOps or GitHub
- Create a new pipeline in Azure DevOps or GitHub using the pipelines.yaml file from deploy folder
- Push the code to the repository			
# Learning Outcomes of the Case Study 
- Create an Azure Service Bus using using azure bicep with topic, queue, subscriptions and role assignment using identity 
- Create an Azure Function App with .NET 8.0 Isolated Model with Identity-based Connection 
- Setup role assignment in Azure Bicep 
- Send message to Azure Service Bus from Azure Function App with .NET 8.0 Isolated Model with Identity-based Connection
- Receive message from Azure Service Bus to Azure Function App with .NET 8.0 Isolated Model with Identity-based Connection 
- Use bogus library to generate fake data.
- Use send messages to topic with multiple subscriptions to broadcast messages to different receivers based on filters
- Use send and receive messages to queue to send messages to a single receiver in a first-in, first-out order
- Use send messages to queue using output binding 
- Use Azure.Messaging.ServiceBus library to publish and subscribe to messages
- Use receive single or multiple messages to receive one or more messages at a time from the service bus
- Configure appsettings in Azure Function App using the Azure Portal or the Azure CLI
- Add appsettings.json file in Azure Function App to store the configuration settings locally
- Register service bus client using service bus namespace to create a connection using the defaultAzureCredential class
- Register service bus client using connection string to create a connection using the connectionString parameter
- Use % while configuring output and input binding in Azure Function App to refer to the app settings values
- Use global using to simplify the using directives and reduce the boilerplate code
- Use infrastructure as code to define and deploy your cloud resources using Azure Bicep or Azure Resource Manager templates
- Use CI/CD as code to automate and orchestrate your build and release pipelines using GitHub Actions or Azure DevOps
- Use C# extension method to add new functionality to existing types without modifying them
- Use dependency injection to inject dependencies into your function classes and methods
- Utilize primary constructors in C# to declare and initialize properties in a concise way
# Extend the Case Study: Todo For Learning 
- Deploy the infrastructure using Azure Bicep template
- Update AzureWebJobsStorage and ServiceBusConfig and run the application locally
- Create New topic and queue in bicep template
- Write new functions to send and receive messages to new topic and queue
