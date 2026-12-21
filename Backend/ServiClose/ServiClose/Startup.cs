using System.Text.Json.Serialization;
using Amazon.Runtime;
using Microsoft.EntityFrameworkCore;
using ServiClose.Data;
using ServiClose.Mappers;
using ServiClose.Middleware;
using ServiClose.Services;
using Amazon.S3;
using Microsoft.Extensions.Options;
using ServiClose.Configuracion;
using ServiClose.Services.Almacenamiento;
using ServiClose.Servicios.Almacenamiento;
using ServiClose.Validaciones;


namespace ServiClose;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        // Configuración de R2Settings a partir del archivo de configuración
        services.Configure<R2Settings>(
            Configuration.GetSection("R2"));

        services.AddSingleton<IAmazonS3>(serviceProvider =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<R2Settings>>()
                .Value;

            var config = new AmazonS3Config
            {
                ServiceURL = settings.ServiceUrl,
                ForcePathStyle = true,
                AuthenticationRegion = "auto"
            };
            
            var credentials = new BasicAWSCredentials(
                settings.AccessKeyId,
                settings.SecretAccessKey);

            return new AmazonS3Client(credentials, config);
        });
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.UnmappedMemberHandling =
                    JsonUnmappedMemberHandling.Disallow);
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddScoped<ImageValidator>();
        services.AddScoped<IImageStorageService, R2ImageStorageService>();
        services.AddSingleton<CategoriaMapper>();
        services.AddSingleton<NegocioMapper>();
        services.AddScoped<ICategoriaServicio, CategoriaServicio>();
        services.AddScoped<INegocioServicio, NegocioServicio>();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                Configuration.GetConnectionString("DefaultConnection")));
        services.AddControllers();
        services.AddEndpointsApiExplorer();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        
        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        app.UseExceptionHandler();

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}