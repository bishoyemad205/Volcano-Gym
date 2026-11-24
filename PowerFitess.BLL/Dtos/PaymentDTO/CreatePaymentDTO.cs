using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.PaymentDTO
{
    public class CreatePaymentDTO
    {
        public PaymentType? paymentType { get; set; }

        public int MemberId { get; set; }

        public int? MembershipId { get; set; }

        public int? BookingId { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
    }
}
