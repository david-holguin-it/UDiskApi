using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Debug;
using Microsoft.OpenApi.Any;
using UDiskApi.Filter;
using UDiskApi.Middlewares;
using UDiskApi.Model.Base.Entity;
using UDiskApi.Model.DTO;
using UDiskApi.Model.Entity;
using UDiskApi.Service.Implementation;
using UDiskApi.Service.Interface;
using UDiskApi.SharedService.Implementation;
using UDiskApi.SharedService.Interface;
using UDiskApi.Util;
using static UDiskApi.Util.Constants;

var builder = WebApplication.CreateBuilder(args);

ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
configurationBuilder.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
var configuration = configurationBuilder.Build();

builder.Services.AddHttpContextAccessor();
// Add services to the container.

builder.Services.AddDbContext<BaseDataDbContext>(opt => opt.UseSqlServer(configuration[ConfigurationKeys.CONNECT_BASEDATA],
    o => o.UseCompatibilityLevel(110)).UseLoggerFactory(new LoggerFactory(new[] { new DebugLoggerProvider() })));

builder.Services.AddDbContext<UDiskManageContext>(opt => opt.UseSqlServer(Constants.GetAppsettingByKey(Constants.ConfigurationKeys.CONNECT_DEFAULT_PATH),
    o => o.UseCompatibilityLevel(110))
            .UseLoggerFactory(new LoggerFactory(new[] { new DebugLoggerProvider() })));




builder.Services.AddScoped(typeof(IUDiskService), typeof(UDiskService));
builder.Services.AddScoped(typeof(ISystemLogService), typeof(SystemLogService));
builder.Services.AddScoped(typeof(ISystemDictionaryService), typeof(SystemDictionaryService));




AutoMapper.IConfigurationProvider config = new MapperConfiguration(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});
builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, Mapper>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()   // Permite cualquier origen
            .AllowAnyMethod()   // Permite GET, POST, PUT, DELETE, etc.
            .AllowAnyHeader();  // Permite cualquier header
    });
});

builder.Services.AddControllers();
builder.Services.AddMemoryCache();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.OperationFilter<SwaggerOperationFilter>();
    options.IncludeXmlComments(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UDiskApi.xml"));  
});
 

var app = builder.Build();

// Configure the HTTP request pipeline.
if (configuration[ConfigurationKeys.ENV] != EnvType.production.ToString())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Debug-Cors", "Middleware reached");
    await next();
});

app.UseRouting();

app.Use(next => context =>
{
    context.Request.EnableBuffering();
    return next(context);
});
app.UseAuthentication();
app.UseAuthorization();

 
app.UseMiddleware<ExceptionMiddleware>();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
