using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddEnvironmentVariables()
    .Build();

string EXCHANGENAME = configuration["CONSUMER_EXCHANGENAME"] ?? "MyFirstExchange";
string QUEUENAME = configuration["CONSUMER_QUEUENAME"] ?? "MyFirstQueue";
string RABBITMQ_USERNAME = configuration["CONSUMER_RABBITMQ_USERNAME"] ?? "guest";
string RABBITMQ_PASSWORD = configuration["CONSUMER_RABBITMQ_PASSWORD"] ?? "guest";
string RABBITMQ_HOSTNAME = configuration["CONSUMER_RABBITMQ_HOSTNAME"] ?? "rabbitmq";
string RABBITMQ_CONNECTIONSTRING = $"amqp://{RABBITMQ_USERNAME}:{RABBITMQ_PASSWORD}@{RABBITMQ_HOSTNAME}/";

Console.WriteLine("Let's start this application!");

var RabbitMQConnector = new RabbitMQConnector(RABBITMQ_CONNECTIONSTRING, 15);

using (var channel = await RabbitMQConnector.CreateNewChannel(true))
{
    await RabbitMQConnector.CreateSubscriberQueue(QUEUENAME, EXCHANGENAME, "#", channel);
    var consumer = new AsyncEventingBasicConsumer(channel);
    consumer.ReceivedAsync += (model, ea) =>
    {
        var body = ea.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);
        Console.WriteLine(" [x] Received {0}", message);
        ((AsyncEventingBasicConsumer)model).Channel.BasicAckAsync(ea.DeliveryTag, false).GetAwaiter().GetResult();
        return Task.CompletedTask;
    };
    consumer.RegisteredAsync += (model, ea) =>
    {
        Console.WriteLine(" Consumer registered");
        return Task.CompletedTask;
    };

    Console.WriteLine(" Start a BasicConsumer");
    _ = channel.BasicConsumeAsync(QUEUENAME, autoAck: false, consumer: consumer).Result;

    while (true) { await Task.Delay(100000); }
}


public class RabbitMQConnector(string Connectionstring, int MaxRetryAttempts)
{    
    public async Task<IChannel> CreateNewChannel(bool retry = false, int retrycounter = 0)
    {
        IConnection? connection = null;
        try
        {
            var factory = new ConnectionFactory() { Uri = new Uri(Connectionstring) }; // Adjust URI if needed.
            connection = await factory.CreateConnectionAsync();
            return await connection.CreateChannelAsync();
        }
        catch
        {
            connection?.Dispose();
            if (retry && retrycounter < MaxRetryAttempts)
            {
                retrycounter++;
                await Console.Out.WriteLineAsync($"Using: {Connectionstring}");
                await Console.Out.WriteLineAsync($"Connection to RabbitMQ failed. Retrying in {retrycounter} seconds");
                await Task.Delay(retrycounter * 1000);
                return await CreateNewChannel(retry, retrycounter);
            }
            throw;
        }
    }

    public async Task CreateSubscriberQueue(string queueName, string exchangeName, string routingKey, IChannel channel)
    {
        QueueDeclareOk queueResult = await channel.QueueDeclareAsync(queue: queueName, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: routingKey);
    }

}