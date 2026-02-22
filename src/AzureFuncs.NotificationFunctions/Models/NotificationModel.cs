namespace AzureFuncs.NotificationFunctions.Models;

/// <summary>
/// Defines the notification model
/// </summary>
public class NotificationModel : NotificationBaseModel
{
    public string Message { get; set; } = default!;
    public UserContactDetailsModel ContactDetails { get; set; } = default!;
}
