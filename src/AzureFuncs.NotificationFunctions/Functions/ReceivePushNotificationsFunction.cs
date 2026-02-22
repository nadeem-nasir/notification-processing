namespace AzureFuncs.NotificationFunctions.Functions;
public class ReceivePushNotificationsFunction(ILogger<ReceivePushNotificationsFunction> logger)
{
    [Function(nameof(ReceivePushNotifications))]
    public void ReceivePushNotifications([ServiceBusTrigger("%ServiceBusConfig:Topic%", "%ServiceBusConfig:PushSubscriptionName%", Connection = "ServiceBusConnection", IsBatched = true)] ServiceBusReceivedMessage[] messages)
    {
        foreach (ServiceBusReceivedMessage message in messages)
        {
            logger.LogInformation("Message ID: {id}", message.MessageId);
            logger.LogInformation("Message Body: {body}", message.Body);
            logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);
        }
    }
}
