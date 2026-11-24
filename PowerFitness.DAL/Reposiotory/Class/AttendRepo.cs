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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PowerFitness.DAL.Reposiotory.Class
{
    public class AttendRepo : IAttendRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public AttendRepo(PoweFitnesDbContext dbContext )
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Booking>> FilterAttendByBookAsync(DateOnly? Date, AttendsStatus? Status, string MemberName, CancellationToken ct = default)
        {
            var filter =  dbContext.bookings.AsNoTracking()
                   .Include(i => i.Attend)
                   .Include(i => i.Session)
                   .Include(i => i.Member)
                   .AsQueryable();
            if (Date.HasValue)
            { 
              filter = filter.Where(b => DateOnly.FromDateTime(b.Session.StartDate) == Date.Value );
            }
            if (Status.HasValue)
            {
                filter = filter.Where(b => b.Attend != null && b.Attend.Status == Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(MemberName))
            {
                filter = filter.Where(b =>
                    b.Member.Name.Contains(MemberName));
            }

            return await filter.ToListAsync(ct);

        }

        public async Task<IEnumerable<Booking>> GetAttendanceByDateAsync(DateOnly date, CancellationToken ct = default)
        {
            var bookings = await dbContext.bookings
               .AsNoTracking()
               .Include(b => b.Member)
               .Include(b => b.Session)
               .ThenInclude(s => s.Trainer)
               .Include(b => b.Attend)
               .Where(b => DateOnly.FromDateTime(b.Session.StartDate) == date)
               .ToListAsync(ct);

            return bookings;
        }

        public async Task<Attend?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var details = await dbContext.attends.AsNoTracking()

               .Include(a => a.Booking)
               .ThenInclude(b => b.Member)
               .Include(a => a.Booking)
               .ThenInclude(b => b.Session)
               .FirstOrDefaultAsync(a => a.Id == id, ct);

            return details;

        }

        public async Task<IEnumerable<Attend>> GetPageDataAsync(CancellationToken ct = default)
        {
            var pages = await dbContext.attends
               .AsNoTracking()
               .Include(a => a.Booking)
               .ThenInclude(b => b.Member)
               .Include(a => a.Booking)
               .ThenInclude(b => b.Session)
               .ToListAsync(ct);
 
            return pages;


        }
    }
}
