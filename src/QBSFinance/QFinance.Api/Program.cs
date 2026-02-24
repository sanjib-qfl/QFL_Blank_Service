using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using QFinance.Application;
using QFinance.Application.Middleware;
using QFinance.Application.StartedService;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Extensions;
using QFinance.Infrastructure.Mapping;
using Serilog;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

#region Serilog
builder.Host.UseSerilog((context, lc) => lc
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .ReadFrom.Configuration(context.Configuration));
#endregion


#region Mapster

//Default
builder.Services.AddMapster();
builder.Services.RegisterMapsterConfiguration();

#endregion


#region DbContext
builder.Services.AddDbContext<ReadDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddDbContext<WriteDBContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("WriteConnection"),
        x => x.MigrationsAssembly(typeof(WriteDBContext).Assembly.FullName)));

//Redis Cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:ConnectionString"];
    options.InstanceName = "QFinance_";
});

#endregion

#region Controllers
builder.Services.AddControllers();
#endregion

#region Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "QFinance API",
        Version = "v1",
        Description = "QFinance Backend API"
    });
});
#endregion
builder.Services.AddHostedService<CachePreloadService>();

#region Dependency Injection
builder.Services.AddRepositoryDependencyInjection();
builder.Services.AddServiceDependencyInjection();
builder.Services.AddFluentApiDependencyInjection();
#endregion

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});


var app = builder.Build();

#region Middleware
app.UseMiddleware<ExceptionMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "QFinance API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
#endregion

app.Run();

