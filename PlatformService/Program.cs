using Microsoft.EntityFrameworkCore;
using PlatformService.AsyncDataServices;
using PlatformService.AsyncDataServices.Grpc;
using PlatformService.SyncDataServices.Http;
using PlatformServices.Data;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
       

        builder.Services.AddScoped<IPlatformRepo, PlatformRepo>();

        builder.Services.AddHttpClient<ICommandDataClient, HttpCommandDataClient>();
        

        builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        // Configure the HTTP request pipeline.
        if (builder.Environment.IsDevelopment())
        {
            Console.WriteLine("--> Using InMem Db");
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("InMem"));
              
        }
        else
        {
            Console.WriteLine("--> Using SqlServer Db");     
            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("PlatformsConn")));
        }

        // RabbitMQ bağlantısı uygulama yaşam döngüsü boyunca tek bir örnek olarak tutulur
        builder.Services.AddSingleton<IMessageBusClient, MessageBusClient>();

        //Register Grpc Dependency Injection
        builder.Services.AddGrpc();

        builder.Services.AddSwaggerGen();

        Console.WriteLine($"--> CommandService Endpoint {builder.Configuration["CommandServiceBaseUrl"]}");

        var app = builder.Build();
        
        //seed the database
        PrepDb.PrepPopulation(app, builder.Environment.IsProduction());
        
        //app.UseAuthorization();

        app.MapControllers();
        //register gRPC service endpoint
        app.MapGrpcService<GrpcPlatformService>();

        // Optional: Allows clients to download/read the proto file over HTTP
        app.MapGet("/protos/platforms.proto", async context =>
        {
            await context.Response.WriteAsync(File.ReadAllText("Protos/platforms.proto"));
        });
        
        if (builder.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
          

        app.Run();
    }
}


