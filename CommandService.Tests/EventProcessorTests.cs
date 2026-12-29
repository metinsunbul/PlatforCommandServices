using System.Text.Json;
using AutoMapper;
using CommandService.Dtos;
using CommandsService.Data;
using CommandsService.EventProcessing;
using CommandsService.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Commandservice.Profiles;

namespace CommandService.Tests;

public class EventProcessorTests
{
    [Fact]
    public async Task ProcessEventAsync_PlatformPublished_CreatesPlatformWhenNotExists()
    {
        var mockRepo = new Mock<ICommandRepo>();
        mockRepo.Setup(r => r.ExternalPlatformExistsAsync(It.IsAny<int>())).ReturnsAsync(false);
        mockRepo.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        var services = new ServiceCollection();
        services.AddSingleton(mockRepo.Object);
        var serviceProvider = services.BuildServiceProvider();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<CommandsProfile>());
        var processor = new EventProcessor(
            serviceProvider.GetRequiredService<IServiceScopeFactory>(),
            config.CreateMapper(),
            NullLogger<EventProcessor>.Instance);

        var payload = JsonSerializer.Serialize(new PlatformPublishedDto
        {
            Id = 10,
            Name = "Docker",
            Event = "Platform_Published"
        });

        await processor.ProcessEventAsync(payload);

        mockRepo.Verify(r => r.CreatePlatform(It.Is<Platform>(p => p.ExternalId == 10 && p.Name == "Docker")), Times.Once);
        mockRepo.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
