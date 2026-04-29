using Serilog;
using Serilog.Sinks.Elasticsearch;
using Microsoft.EntityFrameworkCore;
using PackageTracker.Api.Middleware;
using PackageTracker.Core.Data; 
using PackageTracker.Core.Repositories;
using Serilog.Formatting.Json;

var builder = WebApplication.CreateBuilder(args);


builder.Host.UseSerilog((context, configuration) => 
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithEnvironmentName()
        .WriteTo.Console(new JsonFormatter())
 
        .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(context.Configuration["Elasticsearch:Uri"] ?? "http://localhost:9200"))
        {
            AutoRegisterTemplate = true,
            IndexFormat = "packagetracker-logs-{0:yyyy.MM.dd}",
            NumberOfReplicas = 0, 
            NumberOfShards = 2
        }));


builder.Services.AddExceptionHandler<GlobalExeptionHandler>();
builder.Services.AddProblemDetails(); 

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)));

builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddScoped(provider => provider.GetRequiredService<IRepositoryFactory>().CreatePackageRepository());
builder.Services.AddScoped(provider => provider.GetRequiredService<IRepositoryFactory>().CreateCarrierRepository());
builder.Services.AddScoped(provider => provider.GetRequiredService<IRepositoryFactory>().CreateUserRepository());

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<DataAccessSettings>(builder.Configuration.GetSection("DataAccess"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApiVersioning(setup => {
    setup.AssumeDefaultVersionWhenUnspecified = true;
    setup.ReportApiVersions = true;
});

builder.Services.AddVersionedApiExplorer(setup => {
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

builder.Services.AddAutoMapper(cfg => {}, typeof(PackageTracker.Core.Mappings.MappingProfile).Assembly);

var app = builder.Build();


app.UseExceptionHandler(); 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRequestResponseLogging();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();