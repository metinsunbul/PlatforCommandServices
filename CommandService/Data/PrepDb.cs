using CommandService.SyncDataServices.Grpc;
using CommandsService.Models;

namespace CommandsService.Data
{
    public static class PrepDb
    {
        public static async Task PrepPopulationAsync(IApplicationBuilder applicationBuilder)
        {
            using var serviceScope = applicationBuilder.ApplicationServices.CreateScope();
            
            var grpcClient = serviceScope.ServiceProvider.GetRequiredService<IPlatformDataClient>();
            var platforms = await grpcClient.ReturnAllPlatformsAsync();
            

            var repo = serviceScope.ServiceProvider.GetRequiredService<ICommandRepo>();
            await SeedDataAsync(repo, platforms);
        }

        private static async Task SeedDataAsync(ICommandRepo repo, IEnumerable<Platform> platforms)
        {
            Console.WriteLine("--> Seeding new platforms...");

            foreach (var plat in platforms)
            {
                if (!await repo.ExternalPlatformExistsAsync(plat.ExternalId))
                {
                    repo.CreatePlatform(plat);
                }
            }

            // Eğer repository'nizde SaveChangesAsync varsa onu kullanın:
            await repo.SaveChangesAsync(); 
            
        }
    }
}



// Yapılan Başlıca İyileştirmeler

// • AsNoTracking() Kullanımı: Sadece veri okunan (GetAllPlatformsAsync, GetCommandAsync vb.) sorgularda EF Core'un değişiklik takibi devre dışı bırakılarak bellek tüketimi azaltıldı ve sorgu hızı artırıldı.
// • ArgumentNullException.ThrowIfNull: Modern C# sözdizimi ile null kontrolleri tek satıra indirildi.
// • Nullable Reference Types (Command?): Kayıt bulunamadığında null dönebileceği açıkça belirtilerek derleyici uyarılarının (warning) önüne geçildi.
