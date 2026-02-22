namespace AzureFuncs.NotificationFunctions.Functions;
public class SendNotificationsFunction(ILoggerFactory loggerFactory, IMessagePublisher messagePublisher,
    IMessageSimulatorService messageSimulatorService)
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<SendNotificationsFunction>();

    /// <summary>
    /// The code defines a function named SendNotifications that uses the TimerTrigger attribute to execute the function at a specified schedule. 
    /// The function calls the _messageSimulatorService to generate a message and the _messagePublisher to publish the message to a topic.
    /// The function also logs the current and next execution time of the function.
    /// </summary>
    /// <param name="myTimer"></param>
    /// <returns></returns>
    [Function(nameof(SendNotifications))]
    public async Task SendNotifications([TimerTrigger("0 */5 * * * *", 
        #if DEBUG  
        RunOnStartup= true 
        #endif    
        
        )] TimerInfo myTimer)
    {
        var message = messageSimulatorService.GeneratedMessage();

        var result = await messagePublisher.PublishAsync(message);

        _logger.LogInformation($"C# Timer trigger function executed at: {DateTime.Now}");

        _logger.LogInformation($"Next timer schedule at: {myTimer.ScheduleStatus?.Next}");
    }

    /// <summary>
    /// The code defines a function named SendNotificationsToQueueUsingServiceBusOutput that uses the ServiceBusOutput attribute to send messages to a service bus queue using an output binding. 
    /// The function is triggered by a TimerTrigger attribute that specifies a cron expression for the schedule. 
    /// The function returns a string that contains a new GUID as the message to be sent to the queue. 
    /// The function uses the app settings values for the queue name and the service bus connection string. 
    /// The function also specifies that the output binding is for a queue entity type.
    /// </summary>
    /// <param name="myTimer"></param>
    /// <returns></returns>
    [Function(nameof(SendNotificationsToQueueUsingServiceBusOutput))]
    [ServiceBusOutput("%ServiceBusConfig:OrderQueueName%", Connection = "ServiceBusConnection", EntityType = ServiceBusEntityType.Queue)]
    public string SendNotificationsToQueueUsingServiceBusOutput([TimerTrigger("0 */1 * * * *", 
        #if DEBUG  
        RunOnStartup= true 
        #endif    
        )] TimerInfo myTimer)
    {
        return Guid.NewGuid().ToString();
    }
}
