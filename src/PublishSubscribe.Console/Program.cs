using PublishSubscribe.Core.Brokers;
using PublishSubscribe.Core.Models;
using PublishSubscribe.Core.Services;
using PublishSubscribe.Core.Subscribers;
using PublishSubscribe.Core.Transformations;

var broker = new InMemoryMessageBroker<TextMessage>();
broker.Subscribe(new DisplaySubscriber());
broker.Subscribe(new AuditSubscriber());
broker.Subscribe(new StatisticsSubscriber());

var transformer = new UppercaseTextTransformer();
var publishingService = new MessagePublishingService(
    transformer,
    broker,
    TimeProvider.System);

Console.WriteLine("Publish/Subscribe Demonstration");
Console.WriteLine("Enter a message or type 'exit' to stop.");

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (input is null || string.Equals(input.Trim(), "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    try
    {
        PublishResult publishResult = await publishingService.PublishAsync(
            input,
            CancellationToken.None);

        Console.WriteLine();
        Console.WriteLine($"Published Message ID: {publishResult.MessageId}");
        Console.WriteLine();

        foreach (SubscriberResult subscriberResult in publishResult.SubscriberResults)
        {
            Console.WriteLine($"Subscriber: {subscriberResult.SubscriberName}");
            Console.WriteLine($"Status: {subscriberResult.Status}");

            if (subscriberResult.Status == DeliveryStatus.Delivered)
            {
                Console.WriteLine("Output:");
                Console.WriteLine(subscriberResult.Output);
            }
            else
            {
                Console.WriteLine($"Error: {subscriberResult.ErrorMessage}");
            }

            Console.WriteLine();
        }
    }
    catch (ArgumentException exception)
    {
        Console.WriteLine();
        Console.WriteLine($"Invalid input: {exception.Message}");
        Console.WriteLine();
    }
}
