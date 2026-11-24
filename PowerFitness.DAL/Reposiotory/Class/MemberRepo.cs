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
    public class MemberRepo : GenericRepo<Member, int>, IMemberRepo
    { 
        public MemberRepo(PoweFitnesDbContext dbContext) : base(dbContext)
        {
            
        }
        public async Task<Member?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var Detail = await dbContext.members.AsNoTracking()
                .Include(m=>m.HealthProfile)
                .Include(m=>m.HealthRecords)
                .Include(m => m.Goals )
                .Include(m=>m.Memberships).ThenInclude( m => m.Plan)
                .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id, ct);
            return Detail;
        }

        public async Task<IEnumerable<Member>> GetPageDataAsync(CancellationToken ct = default)
        {
            var item = await dbContext.members.AsNoTracking()
                .Include(m => m.Memberships).ThenInclude(ms=>ms.Plan).OrderByDescending(m=>m.CreateAt).ToListAsync(ct);
            return item;
        }
    }
}
