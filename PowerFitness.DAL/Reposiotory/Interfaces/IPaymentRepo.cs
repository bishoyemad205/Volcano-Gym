using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IPaymentRepo
    {
        Task<IReadOnlyList<Payment>>GetAllPaymentAsync(CancellationToken ct = default);
        Task<IReadOnlyList<Payment>> GetAllPaymentByMember(int MemberId, CancellationToken ct = default);
        Task<Payment?> GetPageDataPaymentDetails(int PaymentId, CancellationToken ct = default);
        Task<IReadOnlyList<Payment>> FilterPaymentAsync(PaymentType? PaymentType , PaymentMethod? PaymentMethod , PaymentStatus? PaymentStatus, CancellationToken ct = default);
        Task<Membership?> GetMembershipWithPlanAsync(int membershipId, CancellationToken ct = default);
        Task<Booking?> GetBookingWithSessionAsync(int bookingId, CancellationToken ct = default);
        Task<bool> HasSuccessfulPaymentAsync(int? membershipId, int? bookingId, CancellationToken ct = default);







    }
}
    