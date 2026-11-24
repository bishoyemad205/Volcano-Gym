using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class ActivityRepo : IActiveLogRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public ActivityRepo(PoweFitnesDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<(List<ActiveLOg> Items, int Total)> GetPageAsync(ActivityLogFilter filter, int page, int pageSize, CancellationToken ct = default)
        {
            var q = dbContext.activityLogs
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrEmpty(filter.Kind))
                q = q.Where(a => a.Kind == filter.Kind);

            if (!string.IsNullOrEmpty(filter.UserId))
                q = q.Where(a => a.UserId == filter.UserId);

            if (filter.From.HasValue)
                q = q.Where(a => a.CreateAt >= filter.From.Value);

            if (filter.To.HasValue)
            {
                var endDate = filter.To.Value.Date.AddDays(1);

                q = q.Where(a => a.CreateAt < endDate);
            }

            var total = await q.CountAsync(ct);

            var items = await q
                .OrderByDescending(a => a.CreateAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, total);


        }
    }
}
