using System.Text;
using RabbitMQ.Client;
using Microsoft.Extensions.Configuration;

Console.WriteLine("Publisher started.");

var configuration = new ConfigurationBuilder()
    .AddEnvironmentVariables()
    .Build();

string EXCHANGENAME = configuration["PUBLISHER_EXCHANGENAME"] ?? "MyFirstExchange";

RabbitMQDemo.CreateExchange(EXCHANGENAME);

while (true)
{
    var message = "This a new message from RabbitMQ! The time is now: " + DateTime.Now.ToString();
    RabbitMQDemo.PublishMessage(
        exchangeName: EXCHANGENAME,
        routingKey: "message",
        body: message
    );
    Console.WriteLine("SENT: " + message);
    Thread.Sleep(1000);
}





public static class RabbitMQDemo
{
    public const string Connectionstring = "amqp://guest:guest@rabbitmq/";
    public const int MaxRetryAttempts = 15;

    public static IChannel CreateNewChannel(bool retry = false, int retrycounter = 0)
    {
        IConnection? connection = null;
        try
        {
            var factory = new ConnectionFactory() { Uri = new Uri(Connectionstring) }; // Adjust URI if needed.
            connection = factory.CreateConnectionAsync().Result;
            return connection.CreateChannelAsync().Result;
        }
        catch
        {
            connection?.Dispose();
            if (retry && retrycounter < MaxRetryAttempts)
            {
                retrycounter++;
                Console.WriteLine($"Connection to RabbitMQ failed. Retrying in {retrycounter} seconds");
                Thread.Sleep(retrycounter * 1000);
                return CreateNewChannel(true, retrycounter);
            }
            throw;
        }
    }

    public static void PublishMessage(string exchangeName, string routingKey, string body, bool autoAck = true)
    {
        var channel = CreateNewChannel();
        var messageBody = Encoding.UTF8.GetBytes(body); // Convert string body to byte array
        channel.BasicPublishAsync(exchange: exchangeName, routingKey: routingKey, mandatory: true, body: messageBody).GetAwaiter().GetResult();
        channel.Dispose();
    }

    public static void CreateExchange(string exchangeName)
    {
        var channel = CreateNewChannel(true);
        channel.ExchangeDeclareAsync(exchange: exchangeName, type: "topic", durable: true, autoDelete: false).GetAwaiter().GetResult();
        channel.Dispose();
    }

    public static void CreateSubscriberQueue(string queueName, string exchangeName, string routingKey)
    {
        var channel = CreateNewChannel();
        QueueDeclareOk queueResult = channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false).Result;
        channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: routingKey).GetAwaiter().GetResult();
        channel.Dispose();
    }

}