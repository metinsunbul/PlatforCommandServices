using AutoMapper;
using CommandService.Dtos;
using CommandsService.Data;
using CommandsService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommandsService.Controllers
{
    [Route("api/c/platforms/{platformId}/[controller]")]
    [ApiController]
    public class CommandsController : ControllerBase
    {
        private readonly ICommandRepo _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<CommandsController> _logger;

        public CommandsController(
            ICommandRepo repository, 
            IMapper mapper,
            ILogger<CommandsController> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CommandReadDto>>> GetCommandsForPlatformAsync(int platformId)
        {
            _logger.LogInformation("--> Hit GetCommandsForPlatform: {PlatformId}", platformId);

            if (!await _repository.PlatformExistsAsync(platformId))
            {
                return NotFound();
            }

            var commands = await _repository.GetCommandsForPlatformAsync(platformId);

            return Ok(_mapper.Map<IEnumerable<CommandReadDto>>(commands));
        }

        // (Not: ASP.NET Core varsayılan olarak metot isimlerinin sonundaki Async ekini route eşleştirmelerinde otomatik kırpar; bu nedenle [HttpGet("{commandId}", Name = "GetCommandForPlatform")] sabit ismini korumak en güvenli yöntemdir.)
        [HttpGet("{commandId}", Name = "GetCommandForPlatform")]
        public async Task<ActionResult<CommandReadDto>> GetCommandForPlatformAsync(int platformId, int commandId)
        {
            _logger.LogInformation("--> Hit GetCommandForPlatform: {PlatformId} / {CommandId}", platformId, commandId);

            if (!await _repository.PlatformExistsAsync(platformId))
            {
                return NotFound();
            }

            var command = await _repository.GetCommandAsync(platformId, commandId);

            if (command is null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<CommandReadDto>(command));
        }

        [HttpPost]
        public async Task<ActionResult<CommandReadDto>> CreateCommandForPlatformAsync(int platformId, CommandCreateDto commandDto)
        {
            _logger.LogInformation("--> Hit CreateCommandForPlatform: {PlatformId}", platformId);

            if (!await _repository.PlatformExistsAsync(platformId))
            {
                return NotFound();
            }

            var command = _mapper.Map<Command>(commandDto);

            _repository.CreateCommand(platformId, command);
            await _repository.SaveChangesAsync();

            var commandReadDto = _mapper.Map<CommandReadDto>(command);

            // return CreatedAtRoute(nameof(GetCommandForPlatformAsync),
            //     new { platformId = platformId, commandId = commandReadDto.Id }, commandReadDto);
            return CreatedAtRoute("GetCommandForPlatform",
                new { platformId = platformId, commandId = commandReadDto.Id }, commandReadDto);

        }
    }
}
