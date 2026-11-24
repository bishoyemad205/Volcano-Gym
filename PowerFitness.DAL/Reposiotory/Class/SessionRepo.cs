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
    public class SessionRepo : ISessionRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public SessionRepo(PoweFitnesDbContext dbContext )
        {
            this.dbContext = dbContext;
        }
        public async Task<Session?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var details = await dbContext.Sessions
               .AsNoTracking()
               .Include(s => s.Trainer)
               .Include(s => s.Category)
               .FirstOrDefaultAsync(s => s.Id == id, ct);

            return details;

        }

        public async Task<IEnumerable<Session>> GetPageDataAsync(CancellationToken ct = default)
        {
            var pages = await dbContext.Sessions.AsNoTracking()
                 .Include(p => p.Trainer)
                 .Include(p => p.Category)
                 .Include(p => p.Bookings).ThenInclude(i => i.Member).ToListAsync();
            return pages;


        }

        public async Task<bool> HasTrainerConfilctAsync(int TrainerId, DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            var trainerdate = await dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == TrainerId && t.StartDate < endDate && t.EndDate > startDate);
            if (trainerdate is null)
                return false;
            return true;

        }

        public async Task<Trainer?> GetTrainerAvailabilty(int trainerid, CancellationToken ct = default)
        {
            return await dbContext.trainers.AsNoTracking()
                        .Include(t => t.TrainerAvailability)
                        .FirstOrDefaultAsync(t => t.Id == trainerid, ct);

        }
    }
}
