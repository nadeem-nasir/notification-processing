namespace AzureFuncs.NotificationFunctions.Infrastructure;
public interface IMessagePublisher
{
    /// <summary>
    ///  This method publishes a notification message to a Service Bus topic using the Service Bus client library for .NET
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    Task<bool> PublishAsync(NotificationModel message);
}

public class MessagePublisher : IMessagePublisher
{
    private readonly ServiceBusClient _serviceBusClient;
    private readonly ServiceBusConfig _serviceBusConfig;
    private readonly ILogger<MessagePublisher> _logger;

    public MessagePublisher(ServiceBusClient serviceBusClient, ServiceBusConfig serviceBusConfig, ILogger<MessagePublisher> logger)
    {
        _serviceBusClient = serviceBusClient;
        _serviceBusConfig = serviceBusConfig;
        _logger = logger;
    }
    /// <summary>
    ///  This method publishes a notification message to a Service Bus topic using the Service Bus client library for .NET
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public async Task<bool> PublishAsync(NotificationModel message)
    {
        ArgumentNullException.ThrowIfNull(nameof(message));

        var messageToPublish = message.ToServiceBusMessage();

        var sender = _serviceBusClient.CreateSender(_serviceBusConfig.Topic);

        await sender.SendMessageAsync(messageToPublish);

        return true;

    }
}