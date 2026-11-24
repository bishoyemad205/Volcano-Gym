using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.PaymentDTO
{
    public class PaymentDto
    {
        public int Id { get; set; }

        public string MemberName { get; set; } = default!;

        public PaymentType PaymentType { get; set; }

        public string? PlanName { get; set; }

        public decimal Amount { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public PaymentStatus PaymentStatus { get; set; }

        public string? Reference { get; set; }

        public DateTime PaymentDate { get; set; }
        public string? ClientSecret { get; set; }
    }
}
