// using CommandsService.Data;
// using CommandsService.Models;

// namespace CommandService.Data
// {
//     public class CommandRepo : ICommandRepo
//     {
//         private readonly AppDbContext _context;

//         public CommandRepo(AppDbContext context)
//         {
//             _context = context;
//         }

//         public bool SaveChanges()
//         {
//             return (_context.SaveChanges() >= 0);
//         }

//         //Platform related methods
//         public IEnumerable<Platform> GetAllPlatforms()
//         {
//             return _context.Platforms.ToList();
//         }

//         public void CreatePlatform(Platform plat)
//         {
//             if (plat == null)
//             {
//                 throw new ArgumentNullException(nameof(plat));
//             }
//             _context.Platforms.Add(plat);
//         }

//         public bool PlatformExists(int platformId)
//         {
//             return _context.Platforms.Any(p => p.Id == platformId);
//         }
//         public bool ExternalPlatformExists(int externalPlatformId)
//         {
//             return _context.Platforms.Any(p => p.ExternalId == externalPlatformId);
//         }

//         //Command related methods
//         public IEnumerable<Command> GetCommandsForPlatform(int platformId)
//         {
//             //return _context.Commands.Where(c => c.PlatformId == platformId).ToList();
//              return _context.Commands
//                 .Where(c => c.PlatformId == platformId)
//                 .OrderBy(c => c.Platform.Name);
//         }

//         public Command? GetCommand(int platformId, int commandId)
//         {
//             //return _context.Commands.FirstOrDefault(c => c.PlatformId == platformId && c.Id == commandId);
//              return _context.Commands
//                 .Where(c => c.PlatformId == platformId && c.Id == commandId)
//                 .FirstOrDefault();
//         }

//         public void CreateCommand(int platformId, Command command)
//         {
//             if (command == null)
//             {
//                 throw new ArgumentNullException(nameof(command));
//             }
//             command.PlatformId = platformId;
//             _context.Commands.Add(command);
//         }

       
//     }
// }


// 2. CommandRepo.cs (Sınıf Güncellemesi)
// Microsoft.EntityFrameworkCore kütüphanesindeki asenkron metotlarla güncellenmiş tam sınıf yapısı:

using CommandsService.Models;
using Microsoft.EntityFrameworkCore;

namespace CommandsService.Data
{
    public class CommandRepo : ICommandRepo
    {
        private readonly AppDbContext _context;

        public CommandRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() >= 0);
        }

        // --- Platforms ---

        public async Task<IEnumerable<Platform>> GetAllPlatformsAsync()
        {
            return await _context.Platforms
                .AsNoTracking()
                .ToListAsync();
        }

        public void CreatePlatform(Platform plat)
        {
            ArgumentNullException.ThrowIfNull(plat);
            _context.Platforms.Add(plat);
        }

        public async Task<bool> PlatformExistsAsync(int platformId)
        {
            return await _context.Platforms.AnyAsync(p => p.Id == platformId);
        }

        public async Task<bool> ExternalPlatformExistsAsync(int externalPlatformId)
        {
            return await _context.Platforms.AnyAsync(p => p.ExternalId == externalPlatformId);
        }

        // --- Commands ---

        public async Task<IEnumerable<Command>> GetCommandsForPlatformAsync(int platformId)
        {
            return await _context.Commands
                .AsNoTracking()
                .Where(c => c.PlatformId == platformId)
                .OrderBy(c => c.Platform!.Name)
                .ToListAsync();
        }

        public async Task<Command?> GetCommandAsync(int platformId, int commandId)
        {
            return await _context.Commands
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.PlatformId == platformId && c.Id == commandId);
        }

        public void CreateCommand(int platformId, Command command)
        {
            ArgumentNullException.ThrowIfNull(command);
            command.PlatformId = platformId;
            _context.Commands.Add(command);
        }
    }
}
