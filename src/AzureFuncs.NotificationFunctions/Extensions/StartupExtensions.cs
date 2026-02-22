namespace AzureFuncs.NotificationFunctions.Extensions;
public static class StartupExtensions
{
    /// <summary>
    /// Add services to the container.
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddServices(this IServiceCollection services)
    {

        services.AddTransient<IMessageSimulatorService, MessageSimulatorService>();

        services.AddSingleton<IMessagePublisher, MessagePublisher>();

        return services;

    }

    /// <summary>
    /// Add the Service Bus client to the container using a connection string
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddServiceBusClientUsingConnectionString(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));

        var serviceBusConnectionString = configuration["ServiceBusConnection"];

        ArgumentNullException.ThrowIfNull(serviceBusConnectionString, nameof(serviceBusConnectionString));

        services.AddAzureClients(clientBuilder => {
            clientBuilder.AddServiceBusClient(serviceBusConnectionString);
        });


        return services;
    }

    /// <summary>
    /// Add the Service Bus client to the container using a  namespace
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddServiceBusClientUsingNamespace(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));

        var fullyQualifiedNamespace = configuration["ServiceBusConnection:FullyQualifiedNamespace"];

        ArgumentNullException.ThrowIfNull(fullyQualifiedNamespace, nameof(fullyQualifiedNamespace));

        services.AddAzureClients(clientBuilder => {

            clientBuilder.AddServiceBusClientWithNamespace(fullyQualifiedNamespace).WithCredential(GetDefaultAzureCredential());
        });

        return services;
    }

    /// <summary>
    /// Define the default Azure credential
    /// </summary>
    /// <returns></returns>
    private static DefaultAzureCredential GetDefaultAzureCredential()
    {
        return new DefaultAzureCredential(new DefaultAzureCredentialOptions {
            //ExcludeEnvironmentCredential = true,
            //ExcludeVisualStudioCredential = true,
            //ExcludeVisualStudioCodeCredential = true,
            //ExcludeAzurePowerShellCredential = true,
            //ExcludeInteractiveBrowserCredential = true,
        });
    }
}
