// using AutoMapper;
// using CommandsService.Models;
// using Grpc.Net.Client;
// using PlatformService;

// namespace CommandService.SyncDataServices.Grpc{
//     public class PlatformDataClient : IPlatformDataClient
//     {
//         private readonly IConfiguration _configuration;
//         private readonly IMapper _mapper;

//         public PlatformDataClient(IConfiguration configuration, IMapper mapper)
//         {
//             _configuration = configuration;
//             _mapper = mapper;
//         }
//         public IEnumerable<Platform> ReturnAllPlatforms()
//         {
//             Console.WriteLine($"--> Calling GRPC Service {_configuration["GrpcPlatform"] }");
//             var channel = GrpcChannel.ForAddress(_configuration["GrpcPlatform"]);
//             var client  = new GrpcPlatform.GrpcPlatformClient(channel);
//             var request = new GetAllRequest();
//             try
//             {
//                 var reply = client.GetAllPlatforms(request);
//                 return _mapper.Map<IEnumerable<Platform>>(reply.Platform);
//             }
//             catch (Exception ex)
//             {
//               Console.WriteLine($"--> Could not call GRPC Server {ex.Message}");
//               return null;   
//             }
//         }
//     }
// }



// Geliştirme Önerileri (Best Practices)

// Kodunuz mevcut haliyle çalışır ancak üretim (production) ortamı için şu iyileştirmeleri yapabilirsiniz:
// 1. Kanal Yönetimi (Performance): GrpcChannel.ForAddress her metot çağrısında yeniden oluşturuluyor. gRPC kanalları maliyetli nesnelerdir ve yeniden kullanılmaları gerekir. Bunun yerine Program.cs içinde AddGrpcClient<GrpcPlatform.GrpcPlatformClient> kullanarak gRPC Client Factory yapısına geçmeniz önerilir.
// 2. Asenkron Yapı: Ağ çağrıları için GetAllPlatforms yerine GetAllPlatformsAsync kullanmak, uygulamanın thread havuzunu (thread pool) bloklamasını önler.
// 3. Null Kontrolü ve Loglama: Console.WriteLine yerine ILogger<PlatformDataClient> kullanmak ve hata durumunda null yerine Enumerable.Empty<Platform>() döndürmek, bu metodu çağıran yerlerde NullReferenceException hatalarını engeller.


// GrpcClientFactory, async/await ve ILogger standartlarına uygun olarak refaktör edilmiş kodunuz aşağıdadır.
// Bu yapı sayesinde her istekte yeni bir kanal oluşturma maliyetinden kurtulur, thread bloklanmalarını önler ve hata durumlarında NullReferenceException riskini ortadan kaldırırsınız.


// 2. PlatformDataClient.cs (Refaktör Edilmiş Sınıf)

// GrpcChannel oluşturma ve IConfiguration okuma sorumluluğu Program.cs tarafına devredildi. İstemci doğrudan Dependency Injection (DI) üzerinden alınır:

using AutoMapper;
using CommandsService.Models;
using Grpc.Core;
using PlatformService;

namespace CommandService.SyncDataServices.Grpc
{
    public class PlatformDataClient : IPlatformDataClient
    {
        private readonly GrpcPlatform.GrpcPlatformClient _client;
        private readonly IMapper _mapper;
        private readonly ILogger<PlatformDataClient> _logger;

        public PlatformDataClient(
            GrpcPlatform.GrpcPlatformClient client,
            IMapper mapper,
            ILogger<PlatformDataClient> logger)
        {
            _client = client;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<Platform>> ReturnAllPlatformsAsync()
        {
            _logger.LogInformation("--> Calling gRPC Service to get all platforms...");
            var request = new GetAllRequest();

            try
            {
                var reply = await _client.GetAllPlatformsAsync(request);
                return _mapper.Map<IEnumerable<Platform>>(reply.Platform);
            }
            catch (RpcException rpcEx)
            {
                _logger.LogError(rpcEx, "--> gRPC server error: {StatusCode} - {Detail}", rpcEx.StatusCode, rpcEx.Status.Detail);
                return Enumerable.Empty<Platform>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "--> Could not call gRPC Server.");
                return Enumerable.Empty<Platform>();
            }
        }
    }
}
