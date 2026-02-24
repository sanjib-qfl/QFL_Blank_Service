using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QFinance.Application.RedisService;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.DBContext.ReadDB;

namespace QFinance.Application.StartedService
{
    public class CachePreloadService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;

        public CachePreloadService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var cacheKey = "App_Messages";

            using var scope = _serviceProvider.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<ReadDbContext>();
            var cache = scope.ServiceProvider.GetRequiredService<IRedisCasheService>();

            // 1️⃣ Remove old cache (if exists)
            await cache.RemoveAsync(cacheKey);
            // Example: preload all categories
            var appMessages = await db.ApplicationMessage.ToListAsync(cancellationToken);

            await cache.SetAsync<List<ApplicationMessageTemplete>>(cacheKey, appMessages); // cache for 1 day

            Console.WriteLine("✅ Redis cache preloaded successfully.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
            => Task.CompletedTask;
    }
}
