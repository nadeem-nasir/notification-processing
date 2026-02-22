namespace AzureFuncs.NotificationFunctions.Models;

/// <summary>
/// Defines the user contact details model
/// </summary>
public class UserContactDetailsModel
{
    public string Name { get; set; } = default!;

    public string Mobile { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string DeviceId { get; set; } = default!;
}
