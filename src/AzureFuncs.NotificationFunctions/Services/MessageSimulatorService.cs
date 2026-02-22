namespace AzureFuncs.NotificationFunctions.Services;

// Define an interface for generating notification messages
public interface IMessageSimulatorService
{
    /// <summary>
    /// The code defines a service class that implements an interface for generating notification messages.
    /// The service class uses the Bogus library to create fake data for the notification model and the user contact details. 
    /// The service class has two methods: one for generating a notification message with a random title, message, and channel type; and one for generating user contact details with a random name, mobile, email, and device id. 
    /// The service class returns a notification model object that contains both the message and the contact details.
    /// </summary>
    /// <returns></returns>
    NotificationModel GeneratedMessage();
}

// Implement the interface using the Bogus library
public class MessageSimulatorService : IMessageSimulatorService
{
    public NotificationModel GeneratedMessage()
    {
        // Create a fake notification model with random title, message, and channel type
        var notificationModel = new Faker<NotificationModel>()
        .RuleFor(i => i.Title, (fake) => fake.Lorem.Sentence())
        .RuleFor(i => i.Message, (fake) => fake.Lorem.Sentence())
        .RuleFor(i => i.NotificationsChannelType, (fake) => fake.PickRandom(new List<NotificationsChannelType> { NotificationsChannelType.email, NotificationsChannelType.sms, NotificationsChannelType.push }))
        .Generate();

        // Add fake contact details to the notification model
        notificationModel.ContactDetails = GenerateContactDetails();

        return notificationModel;
    }

    // Generate fake contact details using the Bogus library
    private static UserContactDetailsModel GenerateContactDetails()
    {
        var userContactDetailsModel = new Faker<UserContactDetailsModel>()
        .RuleFor(i => i.Name, (fake) => fake.Person.FullName)
        .RuleFor(i => i.Mobile, (fake) => fake.Phone.PhoneNumber())
        .RuleFor(i => i.Email, (fake) => fake.Person.Email)
        .RuleFor(i => i.DeviceId, (fake) => Guid.NewGuid().ToString())
        .Generate();

        return userContactDetailsModel;
    }
}

