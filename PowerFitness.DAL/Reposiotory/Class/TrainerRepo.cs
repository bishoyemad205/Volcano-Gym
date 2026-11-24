using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public TrainerRepo(PoweFitnesDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<IEnumerable<Trainer>> FilterTrainerBySpeciality(Specialties? specialties,CancellationToken ct = default)
        {
            var query = dbContext.trainers.AsNoTracking();

            if (specialties.HasValue)
                query = query.Where(t => t.Specialties == specialties.Value);

            return await query.ToListAsync(ct);
        }

        public async Task<Trainer> GetDetailsAsync(int TrainerId, CancellationToken ct = default)
        {
            var details = await dbContext.trainers
                       .AsNoTracking()
                       .Include(t => t.categories)
                       .Include(t => t.session)
                       .FirstOrDefaultAsync(t => t.Id == TrainerId, ct);

            return details;

        }

        public async Task<IEnumerable<Trainer>> GetPageAsync(CancellationToken ct = default)
        {
            var Trainer = await dbContext.trainers.AsNoTracking()
                      .Include(i => i.categories)
                      .Include(i => i.session)
                      .ToListAsync();
            return Trainer;

        }

        public async Task<Trainer?> GetTrainerAvailabilty(int trainerid, CancellationToken ct = default)
        {
            return await dbContext.trainers.AsNoTracking()
             .Include(t => t.TrainerAvailability)
             .FirstOrDefaultAsync(t => t.Id == trainerid, ct);
        }
    }
}
