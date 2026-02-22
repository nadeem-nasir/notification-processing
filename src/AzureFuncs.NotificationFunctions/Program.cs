var host = new HostBuilder()
     .ConfigureAppConfiguration((context, config) => {
         config
         .SetBasePath(Directory.GetCurrentDirectory())
         .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
         .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
         .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true)
         .AddEnvironmentVariables();
     })
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices((hostContext, services) => {
        services.AddOptions<ServiceBusConfig>().Configure<IConfiguration>((settings, configuration) =>
        configuration.GetSection(ServiceBusConfig.ServiceBusConfigSectionName).Bind(settings));
        services.AddSingleton(provider => {
            var config = provider.GetRequiredService<IOptionsSnapshot<ServiceBusConfig>>().Value;

            return config;
        });

        services.AddServiceBusClientUsingNamespace(hostContext.Configuration);

        services.AddServices();
    })

    .Build();

await host.RunAsync();
