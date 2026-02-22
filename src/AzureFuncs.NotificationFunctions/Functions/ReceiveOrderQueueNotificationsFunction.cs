namespace AzureFuncs.NotificationFunctions.Functions;
public class ReceiveOrderQueueNotificationsFunction(ILogger<ReceiveOrderQueueNotificationsFunction> logger)
{
    [Function(nameof(ReceiveOrderQueueNotifications))]
    public void ReceiveOrderQueueNotifications([ServiceBusTrigger("%ServiceBusConfig:OrderQueueName%", Connection = "ServiceBusConnection")] ServiceBusReceivedMessage message)
    {
        logger.LogInformation("Message ID: {id}", message.MessageId);
        logger.LogInformation("Message Body: {body}", message.Body);
        logger.LogInformation("Message Content-Type: {contentType}", message.ContentType);
    }
}
