using System.Text.Json;
using AutoMapper;
using CommandService.Dtos;
using CommandService.EventProcessing;
using CommandsService.Data;
using CommandsService.Models;

namespace CommandsService.EventProcessing
{ 
    /*2. Event Processor (IEventProcessor.cs & EventProcessor.cs)
        Because MessageBusSubscriber is a Singleton (BackgroundService) while ICommandRepo is Scoped, use IServiceScopeFactory to resolve the repository safely. Create CommandService/EventProcessing/EventProcessor.cs:*/
    public class EventProcessor : IEventProcessor
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMapper _mapper;
        private readonly ILogger<EventProcessor> _logger;

        public EventProcessor(
            IServiceScopeFactory scopeFactory, 
            IMapper mapper,
            ILogger<EventProcessor> logger)
        {
            _scopeFactory = scopeFactory;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task ProcessEventAsync(string message)
        {
            var eventType = DetermineEvent(message);

            // switch (eventType)
            // {
            //     case EventType.PlatformPublished:
            //         Console.WriteLine("--> Platform Published Event Detected");
            //         break;
            //     default:
            //         Console.WriteLine("--> Could not determine the event type");
            //         break;
            // }

            switch (eventType)
            {
                case EventType.PlatformPublished:
                    await AddPlatformAsync(message);
                    break;
                default:
                    break;
            }
        }

        private EventType DetermineEvent(string notificationMessage)
        {
            _logger.LogInformation("--> Determining Event");

            var eventType = JsonSerializer.Deserialize<GenericEventDto>(notificationMessage);

            // switch (eventType?.Event)
            // {
            //     case "Platform_Published":
            //         Console.WriteLine("--> Platform Published Event Detected");
            //         return EventType.PlatformPublished;
            //     default:
            //         Console.WriteLine("--> Could not determine the event type");
            //         return EventType.Undetermined;
            // }

            return eventType?.Event switch
            {
                "Platform_Published" => EventType.PlatformPublished,
                _ => EventType.Undetermined
            };
        }

         private async Task AddPlatformAsync(string platformPublishedMessage)
        {
            using var scope = _scopeFactory.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<ICommandRepo>();

            var platformPublishedDto = JsonSerializer.Deserialize<PlatformPublishedDto>(platformPublishedMessage);

            if (platformPublishedDto is null)
            {
                _logger.LogWarning("--> Could not deserialize PlatformPublishedDto");
                return;
            }

            try
            {
                var plat = _mapper.Map<Platform>(platformPublishedDto);
                if (!await repo.ExternalPlatformExistsAsync(plat.ExternalId))
                {
                    repo.CreatePlatform(plat);
                    await repo.SaveChangesAsync();
                    _logger.LogInformation("--> Platform added!");
                }
                else
                {
                    _logger.LogInformation("--> Platform already exists...");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "--> Could not add Platform to DB");
            }
        }
    }

    enum EventType
    {
        PlatformPublished,
        Undetermined
    }
}