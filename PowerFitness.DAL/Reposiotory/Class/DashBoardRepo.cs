using Microsoft.EntityFrameworkCore;
using PowerFitess.BLL.Dtos.DasboardDTO;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class DashBoardRepo : IDashBoardRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public DashBoardRepo(PoweFitnesDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<int> CountActiveMembersAsync(DateTime today, CancellationToken ct = default)
        {
            var count = await dbContext.members.CountAsync(m => m.Memberships.Any(ms => ms.StartDate <= today && ms.EndDate >= today), ct);

            return count;
        }

        public async Task<int> CountNewMembersAsync(DateTime from, CancellationToken ct = default)
        {
            var count = await dbContext.members.CountAsync(m => m.CreateAt >= from, ct);
            return count;
        }

        public async Task<List<ToDaySession>> GetTodaySessionsAsync(DateTime today, CancellationToken ct = default)
        {
            var startOfDay = today.Date;
            var endOfDay = startOfDay.AddDays(1);

            var sessions = await dbContext.Sessions.Where(s => s.StartDate >= startOfDay && s.StartDate < endOfDay)

             .Select(s => new ToDaySession(
                s.Title,
                s.Trainer.Name,
                s.StartDate,
                s.Bookings.Count(),
                s.Capacity
            
             ))
           .ToListAsync(ct);

            return sessions;
        }

        public async Task<decimal> RevenueAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            var revenue = await dbContext.payments.Where(p => p.CreateAt >= from && p.CreateAt < to)

            .SumAsync(p => (decimal?)p.Amount, ct);
            return revenue ?? 0;
        }

        public async Task<List<DailyRevenue>> RevenueByDayAsync(DateTime from, CancellationToken ct = default)
        {
          var revenue = await dbContext.payments.Where(p => p.CreateAt >= from)

               .GroupBy(p => p.CreateAt.Date)
              .Select(g => new DailyRevenue(DateOnly.FromDateTime(g.Key),g.Sum(p => p.Amount)))


              .OrderBy(x => x.Day)

            .ToListAsync(ct);

             return revenue;
        }
    }
}
