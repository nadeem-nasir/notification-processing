namespace AzureFuncs.NotificationFunctions.Models;

/// <summary>
/// Defines the notification base model
/// </summary>
public abstract class NotificationBaseModel
{
    public string Title { get; set; } = default!;
    public DateTime Created { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public NotificationsChannelType NotificationsChannelType { get; set; }
}
