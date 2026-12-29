using System.Text;
using CommandService.EventProcessing;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CommandsService.AsyncDataServices
{
    public class MessageBusSubscriber : BackgroundService
    {
        private readonly IConfiguration _configuration;
        private readonly IEventProcessor _eventProcessor;
        private readonly ILogger<MessageBusSubscriber> _logger;
        
        private IConnection? _connection;
        private IChannel? _channel;
        private string _queueName = string.Empty;

        public MessageBusSubscriber(
            IConfiguration configuration,
            IEventProcessor eventProcessor,
            ILogger<MessageBusSubscriber> logger)
        {
            _configuration = configuration;
            _eventProcessor = eventProcessor;
            _logger = logger;
        }

        private async Task InitializeRabbitMQAsync(CancellationToken cancellationToken)
        {
           var factory = new ConnectionFactory
            {
                HostName = _configuration["RabbitMQHost"] ?? "localhost",
                Port = int.TryParse(_configuration["RabbitMQPort"], out var port) ? port : 5672,
                UserName = _configuration["RabbitMQUserName"] ?? "guest",
                Password = _configuration["RabbitMQPassword"] ?? "guest",
                // configure ConnectionFactory with automatic recovery so future broker restarts never require manual pod restarts:
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(5),
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await _channel.ExchangeDeclareAsync(
                exchange: "trigger",
                type: ExchangeType.Fanout,
                cancellationToken: cancellationToken);

            var queueDeclareOk = await _channel.QueueDeclareAsync(cancellationToken: cancellationToken);
            _queueName = queueDeclareOk.QueueName;

            await _channel.QueueBindAsync(
                queue: _queueName,
                exchange: "trigger",
                routingKey: string.Empty,
                cancellationToken: cancellationToken);

            _logger.LogInformation("--> Listening on the Message Bus...");

            _connection.ConnectionShutdownAsync += RabbitMQ_ConnectionShutdownAsync;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await InitializeRabbitMQAsync(stoppingToken);
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "--> Could not connect to RabbitMQ. Retrying in 5 seconds...");
                    await Task.Delay(5000, stoppingToken);
                }
            }

            if (_channel is null) return;

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                _logger.LogInformation("--> Event Received!");

                var body = ea.Body;
                var notificationMessage = Encoding.UTF8.GetString(body.ToArray());

                await _eventProcessor.ProcessEventAsync(notificationMessage);
            };

            await _channel.BasicConsumeAsync(
                queue: _queueName,
                autoAck: true,
                consumer: consumer,
                cancellationToken: stoppingToken);

            // Servis durdurulana kadar arka planda dinlemeye devam et
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private Task RabbitMQ_ConnectionShutdownAsync(object sender, ShutdownEventArgs e)
        {
            _logger.LogWarning("--> Connection Shutdown: {ReplyText}", e.ReplyText);
            return Task.CompletedTask;
        }

        public override async void Dispose()
        {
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

            base.Dispose();
        }
    }
}
