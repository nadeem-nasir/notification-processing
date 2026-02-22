namespace AzureFuncs.NotificationFunctions.Functions;
public class ReceiveSmsNotificationsFunction(ILogger<ReceiveSmsNotificationsFunction> logger)
{
    [Function(nameof(ReceiveSmsNotifications))]
    public void ReceiveSmsNotifications([ServiceBusTrigger("%ServiceBusConfig:Topic%", "%ServiceBusConfig:SMSSubscriptionName%", Connection = "ServiceBusConnection")] ServiceBusReceivedMessage message)
    {
        logger.LogInformation("Message ID: {id}", message.MessageId);
        logger.LogInformation("Message Body: {body}", message.Body);
        logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);
    }
}
