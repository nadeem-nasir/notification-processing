namespace AzureFuncs.NotificationFunctions.Configs;

/// <summary>
/// Defines the service bus config
/// </summary>
public class ServiceBusConfig
{
    public const string ServiceBusConfigSectionName = nameof(ServiceBusConfig);
    public string Topic { get; set; } = default!;
    public string EmailSubscriptionName { get; set; } = default!;
    public string SMSSubscriptionName { get; set; } = default!;
    public string PushSubscriptionName { get; set; } = default!;
    public string OrderQueueName { get; set; } = default!;

}
