using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PlatformService.AsyncDataServices;
using PlatformService.Controllers;
using PlatformService.Dtos;
using PlatformService.Profiles;
using PlatformService.SyncDataServices.Http;
using PlatformServices.Data;
using PlatformServices.Models;

namespace PlatformService.Tests;

public class PlatformsControllerTests
{
    private readonly Mock<IPlatformRepo> _mockRepo = new();
    private readonly Mock<ICommandDataClient> _mockCommandClient = new();
    private readonly Mock<IMessageBusClient> _mockMessageBus = new();
    private readonly IMapper _mapper;

    public PlatformsControllerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<PlatformProfiles>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public void GetPlatforms_ReturnsOkWithPlatforms()
    {
        _mockRepo.Setup(r => r.GetAllPlatforms()).Returns(new List<Platform>
        {
            new() { Id = 1, Name = ".NET", Publisher = "Microsoft", Cost = "Free" }
        });

        var controller = new PlatformsController(_mockRepo.Object, _mapper, _mockCommandClient.Object, _mockMessageBus.Object);
        var result = controller.GetPlatforms();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<PlatformReadDto>>(okResult.Value);
        Assert.Single(items);
    }
}
