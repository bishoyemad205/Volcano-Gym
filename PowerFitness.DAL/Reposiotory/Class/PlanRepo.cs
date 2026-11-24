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
    public class PlanRepo : IPlanRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public PlanRepo( PoweFitnesDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Plan?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var plan = await dbContext.plans.AsNoTracking()
                  .Include(p => p.memberships)
                  .FirstOrDefaultAsync(p => p.Id == id, ct);

            return plan;
        }

    
    }
}
