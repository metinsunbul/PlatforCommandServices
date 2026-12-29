using System.Text;
using System.Text.Json;
using PlatformService.Dtos;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace PlatformService.AsyncDataServices // Not: Genelde AsyncDataServices altında tutulur
{
    public class MessageBusClient : IMessageBusClient, IAsyncDisposable
    {
        private readonly IConfiguration _configuration;
        private readonly IConnection? _connection;
        private readonly IChannel? _channel;

        public MessageBusClient(IConfiguration configuration)
        {
            _configuration = configuration;
 
            var hostName = _configuration["RabbitMQHost"] ?? "localhost";
            var port = int.Parse(_configuration["RabbitMQPort"] ?? "5672");
            var useSsl = bool.Parse(_configuration["RabbitMQUseSsl"] ?? "false");

            var factory = new ConnectionFactory()
            {
                HostName = hostName,
                Port = port,
                UserName = _configuration["RabbitMQUserName"] ?? "guest",
                Password = _configuration["RabbitMQPassword"] ?? "guest",
                // configure ConnectionFactory with automatic recovery so future broker restarts never require manual pod restarts:
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
                Ssl = new SslOption
                {
                    Enabled = useSsl,
                    ServerName = hostName
                }
            };
            try
            {
                _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
                _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

                _channel.ExchangeDeclareAsync(
                    exchange: "trigger",
                    type: ExchangeType.Fanout
                ).GetAwaiter().GetResult();

                _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdownAsync;

                Console.WriteLine("--> Connected to Message Bus");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not connect to the Message Bus: {ex.Message}");
            }
        }

        public async Task PublishNewPlatformAsync(PlatformPublishedDto platformPublishedDto)
        {
            var message = JsonSerializer.Serialize(platformPublishedDto);

            if (_connection is { IsOpen: true } && _channel is { IsOpen: true })
            {
                Console.WriteLine("--> RabbitMQ Connection Open, sending message...");
                await SendMessageAsync(message);
            }
            else
            {
                Console.WriteLine("--> RabbitMQ Connection Closed, not sending");
            }
        }

        // Eğer arayüzünüz (IMessageBusClient) senkron void tanımlıysa bunu kullanabilirsiniz:
        public void PublishNewPlatform(PlatformPublishedDto platformPublishedDto)
        {
            PublishNewPlatformAsync(platformPublishedDto).GetAwaiter().GetResult();
        }

        private async Task SendMessageAsync(string message)
        {
            var body = Encoding.UTF8.GetBytes(message);

            await _channel!.BasicPublishAsync(
                exchange: "trigger",
                routingKey: string.Empty,
                body: body
            );

            Console.WriteLine($"--> We have sent {message}");
        }

        private Task RabbitMQ_ConnectionShutdownAsync(object sender, ShutdownEventArgs @event)
        {
            Console.WriteLine("--> RabbitMQ Connection Shutdown");
            return Task.CompletedTask;
        }

        public async ValueTask DisposeAsync()
        {
            Console.WriteLine("--> MessageBus Disposed");
            if (_channel is { IsOpen: true })
            {
                await _channel.CloseAsync();
                await _channel.DisposeAsync();
            }

            if (_connection is { IsOpen: true })
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
            }
        }
    }
}
