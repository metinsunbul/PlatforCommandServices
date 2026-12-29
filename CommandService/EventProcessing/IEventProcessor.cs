namespace CommandService.EventProcessing
{
    /*2. Event Processor (IEventProcessor.cs & EventProcessor.cs)
Because MessageBusSubscriber is a Singleton (BackgroundService) while ICommandRepo is Scoped, use IServiceScopeFactory to resolve the repository safely. Create CommandService/EventProcessing/EventProcessor.cs:*/
    public interface IEventProcessor
    {
        Task ProcessEventAsync(string message);
    }
}
