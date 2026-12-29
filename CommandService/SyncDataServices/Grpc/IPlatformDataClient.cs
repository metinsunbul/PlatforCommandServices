// using CommandsService.Models;

// namespace CommandService.SyncDataServices.Grpc
// {
//     public interface IPlatformDataClient
//     {
//         IEnumerable<Platform> ReturnAllPlatforms();
//     }
// }


// GrpcClientFactory, async/await ve ILogger standartlarına uygun olarak refaktör edilmiş kodunuz aşağıdadır.
// Bu yapı sayesinde her istekte yeni bir kanal oluşturma maliyetinden kurtulur, thread bloklanmalarını önler ve hata durumlarında NullReferenceException riskini ortadan kaldırırsınız.

// 1. IPlatformDataClient.cs (Arayüz Güncellemesi)

// Metot asenkron hale getirildiği için arayüzünüzü (interface) şu şekilde güncellemelisiniz:

using CommandsService.Models;

namespace CommandService.SyncDataServices.Grpc
{
    public interface IPlatformDataClient
    {
        Task<IEnumerable<Platform>> ReturnAllPlatformsAsync();
    }
}
