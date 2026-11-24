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
    public class BookingRepo : IBookingRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public BookingRepo(PoweFitnesDbContext dbContext )
        {
            this.dbContext = dbContext;
        }

        public async Task<Booking?> GetDetailsAsync(int id, CancellationToken ct = default)
        {
            var detais = await dbContext.bookings.AsNoTracking()
             .Include(b => b.Member)
             .Include(b => b.Session).ThenInclude(s => s.Trainer)
             .Include(b => b.Session).ThenInclude(s => s.Category)
             .Include(b => b.payments).AsSplitQuery().FirstOrDefaultAsync(b => b.Id == id, ct);
             return detais;

        }

        public async Task<IEnumerable<Booking>> GetPageDataAsync(CancellationToken ct = default)
        {
           var item = await dbContext.bookings.AsNoTracking()
                     .Include(b => b.Member)
                     .Include(b => b.Session).ThenInclude(s => s.Trainer)
                     .Include(b => b.Session).ThenInclude(s => s.Category)
                     .Include(b => b.payments).OrderByDescending(b => b.CreateAt).AsSplitQuery().ToListAsync(ct);

            return item;


        }

        public async Task<Trainer?> GetTrainerAvailabilty(int trainerid, CancellationToken ct = default)
        {
            return await dbContext.trainers.AsNoTracking()
                        .Include(t => t.TrainerAvailability)
                        .FirstOrDefaultAsync(t => t.Id == trainerid, ct);
          
        }

        public async Task<bool> HasTrainerConfilctAsync(int TrainerId, DateTime startDate, DateTime endDate, CancellationToken ct = default)
        {
            var trainerdate = await dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == TrainerId && t.StartDate < endDate && t.EndDate > startDate);
            if(trainerdate is null)
                return false;
            return true;

        }
    }
 }

