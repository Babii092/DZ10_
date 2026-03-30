using CatsApi.Data;
using Microsoft.EntityFrameworkCore;

namespace CatsApi.Services
{
    public class RandomCatService : BackgroundService
    {
        private readonly IServiceProvider _provider;

        public RandomCatService(IServiceProvider provider)
        {
            _provider = provider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var cats = await db.Cats.ToListAsync(stoppingToken);
                if (cats.Any())
                {
                    var random = cats[new Random().Next(cats.Count)];
                    Console.WriteLine($"Random cat: {random.Name}, Age: {random.Age}");
                }
                else
                {
                    Console.WriteLine("No cats in DB");
                }

                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}
