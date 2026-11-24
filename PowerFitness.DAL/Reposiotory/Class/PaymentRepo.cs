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
    public class PaymentRepo : IPaymentRepo
    {
        private readonly PoweFitnesDbContext dbContext;

        public PaymentRepo(PoweFitnesDbContext dbContext )
        {
            this.dbContext = dbContext;
        }
        public async Task<IReadOnlyList<Payment>> FilterPaymentAsync(PaymentType? paymentType, PaymentMethod? paymentMethod, PaymentStatus? paymentStatus, CancellationToken ct = default)
        {
            var query =  dbContext.payments.AsNoTracking()
               .Include(p => p.membership)
               .Include(p => p.Booking)
               .AsQueryable();
            if (paymentType.HasValue)
            {
                if (paymentType == PaymentType.Membership)
                {
                    query = query.Where(p => p.MembershipId != null);
                }
                if(paymentType == PaymentType.PrivateSession)
                {
                    query = query.Where(p => p.Booking != null);
                }
            }


            if (paymentMethod.HasValue)
            {
                query = query.Where(p => p.PaymentMethod == paymentMethod.Value);
            }

            if (paymentStatus.HasValue)
            {
                query = query.Where(p => p.PaymentStatus == paymentStatus.Value);
            }

            return await query.ToListAsync(ct);




        }

        public async Task<IReadOnlyList<Payment>> GetAllPaymentAsync(CancellationToken ct = default)
        {
            var payment = await dbContext.payments.AsNoTracking()
                .Include(i => i.membership)
                .Include(i => i.Booking)
                .AsSplitQuery()
                .ToListAsync(ct);
            return payment;
        }

        public async Task<IReadOnlyList<Payment>> GetAllPaymentByMember(int MemberId, CancellationToken ct = default)
        {
            return await dbContext.payments.AsNoTracking()

              .Include(p => p.membership)
               .Include(p => p.Booking)
              .Where(p => (p.membership != null && p.membership.MemberId == MemberId) || (p.Booking != null && p.Booking.MemberId == MemberId))


          .ToListAsync(ct);
        }

        public async Task<Booking?> GetBookingWithSessionAsync(int bookingId, CancellationToken ct = default)
        {
            return await dbContext.bookings.Include(b => b.Session).FirstOrDefaultAsync(b => b.Id == bookingId, ct);


        }

        public async Task<Membership?> GetMembershipWithPlanAsync(int membershipId, CancellationToken ct = default)
        {
            return await dbContext.memberShips.Include(m => m.Plan).FirstOrDefaultAsync(m => m.Id == membershipId, ct);
        }



        public async Task<Payment?> GetPageDataPaymentDetails(int PaymentId, CancellationToken ct = default)
        {
            var payments = await dbContext.payments.AsNoTracking()
                 
                  .Include(i => i.Booking).ThenInclude(i => i.Member)
                  .Include(p => p.membership).ThenInclude(m => m.Member)
                  .FirstOrDefaultAsync(i => i.Id == PaymentId);
            return payments;
                
                
        }

        public async Task<bool> HasSuccessfulPaymentAsync(int? membershipId, int? bookingId, CancellationToken ct = default)
        {
            return await dbContext.payments.AnyAsync(p => p.PaymentStatus == PaymentStatus.Paid
            && ((membershipId.HasValue && p.MembershipId == membershipId)
            || 
            (bookingId.HasValue && p.BookingId == bookingId)), ct);

        }
    }
}
