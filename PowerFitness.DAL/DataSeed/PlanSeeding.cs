using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PowerFitness.DAL.DataSeed
{
    public class PlanSeeding : IDataSeeder
    {
        private readonly PoweFitnesDbContext dbContext;
        private readonly ILogger<PlanSeeding> logger;

        public PlanSeeding(PoweFitnesDbContext dbContext, ILogger<PlanSeeding> logger)
        {
            this.dbContext = dbContext;
            this.logger = logger;
        }
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pending = await dbContext.Database.GetPendingMigrationsAsync();
                if (pending.Count() > 0)

                    await dbContext.Database.MigrateAsync();

                var SeedPath = Path.Combine(AppContext.BaseDirectory, "Data");
                await SeedingIfEmpatyAsync<Plan>(SeedPath, "Plan.json", ct);


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Field to Seeded Data");

            }
        }


        private async Task SeedingIfEmpatyAsync<T>(string Root, string fileName, CancellationToken ct) where T : class
        {
            if (await dbContext.Set<T>().AnyAsync()) return;
            var FilePath = Path.Combine(Root, fileName);


            if (!File.Exists(FilePath))
            {
                logger.LogWarning($"File Not Found {FilePath}");
                return;
            }


            await using var stream = File.OpenRead(FilePath);

            var item = await JsonSerializer.DeserializeAsync<List<T>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }, ct);
            if (item?.Count > 0)
            {
                await dbContext.Set<T>().AddRangeAsync(item, ct);
            }
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
