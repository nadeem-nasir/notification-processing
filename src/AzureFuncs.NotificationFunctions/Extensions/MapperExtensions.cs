namespace AzureFuncs.NotificationFunctions.Extensions;
public static class MapperExtensions
{
    private static readonly JsonSerializerOptions options = new() { Converters = { new JsonStringEnumConverter() } };
    
    /// <summary>
    /// Maps the notification model to a service bus message
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static ServiceBusMessage ToServiceBusMessage(this NotificationModel message)
    {
        // Create a new Service Bus message with the serialized notification model as the body
        var messageToPublish = new ServiceBusMessage(JsonSerializer.Serialize(message, options)) {
            // Set the subject, content type, and correlation ID properties of the message
            Subject = nameof(NotificationModel),
            ContentType = MediaTypeNames.Application.Json,
            CorrelationId = Guid.NewGuid().ToString("N"),
        };

        messageToPublish.ApplicationProperties.Add("NotificationsChannelType", message.NotificationsChannelType.ToString());

        return messageToPublish;
    }
}
