namespace AzureFuncs.NotificationFunctions.Functions;
public class ReceiveEmailNotificationsFunction(ILogger<ReceiveEmailNotificationsFunction> logger)
{
    private readonly ILogger<ReceiveEmailNotificationsFunction> _logger = logger;

    /// <summary>
    /// define the function to receive email notifications
    /// </summary>
    /// <param name="message"></param>
    [Function(nameof(ReceiveEmailNotifications))]
    public void ReceiveEmailNotifications([ServiceBusTrigger("%ServiceBusConfig:Topic%", "%ServiceBusConfig:EmailSubscriptionName%", Connection = "ServiceBusConnection")] ServiceBusReceivedMessage message)
    {
        _logger.LogInformation("Message ID: {id}", message.MessageId);
        _logger.LogInformation("Message Body: {body}", message.Body);
        _logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);
    }
}
