using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Payment : BaseEntities
    {
        
        public Booking? Booking { get; set; } = default!;
        public int? BookingId { get; set; }
        public Membership? membership { get; set; } = default!;
        public int? MembershipId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string? TransactionReference { get; set; }
        public PaymentType PaymentType { get; set; }
        public string PaymentIntentId { get; } = default!;  
        public string ClientSecret { get; } = default!;
    }
}
