using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using QFinance.Api.Middleware;
using QFinance.Application;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.Extensions;
using QFinance.Infrastructure.Mapping;
using Serilog;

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
builder.Services.AddMapster();
// Register Mapster
//var config = TypeAdapterConfig.GlobalSettings;
//builder.Services.AddSingleton(config);
//builder.Services.AddScoped<IMapper, ServiceMapper>();
#endregion

#region Dependency Injection
builder.Services.AddRepositoryDependencyInjection();
builder.Services.AddServiceDependencyInjection();
#endregion

#region DbContext
builder.Services.AddDbContext<ReadDbContext>(options =>
    options.UseNpgsql(
        connectionString,
        x => x.MigrationsAssembly(typeof(ReadDbContext).Assembly.FullName)));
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
app.UseAuthorization();
app.MapControllers();
#endregion

app.Run();

