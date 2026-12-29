// using CommandsService.Models;

// namespace CommandService.Data
// {
//     public interface ICommandRepo
//     {
//         bool SaveChanges();

//         //Platform related methods
//         IEnumerable<Platform> GetAllPlatforms();
//         void CreatePlatform(Platform plat);
//         bool PlatformExists(int platformId);
//         bool ExternalPlatformExists(int externalPlatformId);

//         //Command related methods
//         IEnumerable<Command> GetCommandsForPlatform(int platformId);
//         Command? GetCommand(int platformId, int commandId);
//         void CreateCommand(int platformId, Command command);
//     }
// }


// 1. ICommandRepo.cs (Arayüz Güncellemesi)
// Veritabanı I/O işlemi yapan tüm metotlar Task ve Task<T> dönecek şekilde güncellenmiştir. (CreatePlatform ve CreateCommand metotları veriyi yalnızca bellekteki Change Tracker'a eklediği için senkron kalmaya devam eder):

using CommandsService.Models;

namespace CommandsService.Data
{
    public interface ICommandRepo
    {
        Task<bool> SaveChangesAsync();

        // Platforms
        Task<IEnumerable<Platform>> GetAllPlatformsAsync();
        void CreatePlatform(Platform plat);
        Task<bool> PlatformExistsAsync(int platformId);
        Task<bool> ExternalPlatformExistsAsync(int externalPlatformId);

        // Commands
        Task<IEnumerable<Command>> GetCommandsForPlatformAsync(int platformId);
        Task<Command?> GetCommandAsync(int platformId, int commandId);
        void CreateCommand(int platformId, Command command);
    }
}
