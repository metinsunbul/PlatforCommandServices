using CommandService.EventProcessing;
using CommandService.SyncDataServices.Grpc;
using CommandsService.AsyncDataServices;
using CommandsService.Data;
using CommandsService.EventProcessing;
using Microsoft.EntityFrameworkCore;
using PlatformService;

var builder = WebApplication.CreateBuilder(args);

// 1. Controller servislerini konteynere ekleyin
builder.Services.AddControllers(); 
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("InMem"));
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddScoped<ICommandRepo, CommandRepo>();   

/*5. Register Services in CommandService/Program.cs
    Add both registrations before var app = builder.Build();:*/
builder.Services.AddSingleton<IEventProcessor, EventProcessor>();
builder.Services.AddHostedService<MessageBusSubscriber>();



// 3. Program.cs (Servis Kaydı)
// Grpc.Net.ClientFactory NuGet paketinin projenizde yüklü olduğundan emin olun ve servis kayıtlarını Program.cs içine ekleyin:
// GrpcClientFactory kaydı (Kanal yönetimini otomatik yapar)

// Yapılan Başlıca İyileştirmeler
// • Otomatik Kanal Yönetimi: AddGrpcClient kullanımı, HTTP/2 bağlantılarının havuzlanmasını (connection pooling) ve ömrünün yönetilmesini otomatik hale getirir.
// • Özel Hata Yakalama (RpcException): Ağ veya sunucu kaynaklı gRPC hatalarını standart hatalardan ayırarak daha detaylı loglama sağlar.
// • Güvenli Dönüş Değeri: Hata durumunda null yerine Enumerable.Empty<Platform>() döndürülerek bu metodu çağıran sınıflarda ekstra null kontrolü yapma zorunluluğu kaldırıldı.

builder.Services.AddGrpcClient<GrpcPlatform.GrpcPlatformClient>(options =>
{
    var grpcUrl = builder.Configuration["GrpcPlatform"];
    if (string.IsNullOrWhiteSpace(grpcUrl))
    {
        throw new InvalidOperationException("GrpcPlatform URL is missing in configuration.");
    }
    options.Address = new Uri(grpcUrl);
});

// Client sınıfının DI kaydı
builder.Services.AddScoped<IPlatformDataClient, PlatformDataClient>();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// 2. Controller rotalarını (endpoint'lerini) haritalayın
app.MapControllers(); 

 if (builder.Environment.IsDevelopment())
 {
    app.UseSwagger();
    app.UseSwaggerUI();
 }


await PrepDb.PrepPopulationAsync(app);


app.Run();
