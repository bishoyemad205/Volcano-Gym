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
    public class MemberShipRepo : IMemberShipRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public MemberShipRepo(PoweFitnesDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Membership?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var Details = await dbContext.memberShips.AsNoTracking()
                     .Include(m => m.Member)
                     .Include(m => m.Plan)
                     .Include(m => m.payments)
                     .FirstOrDefaultAsync(m => m.Id == id, ct);
            return Details;
        }

        public async Task<IEnumerable<Membership>> GetPageDataAsync(CancellationToken ct = default)
        {
            var page = await dbContext.memberShips.AsNoTracking()
                     .Include(m => m.Member)
                     .Include(m => m.Plan)
                     .Include(m => m.payments)
                     .ToListAsync(ct);
                     return page;
        }

    }
    
}
