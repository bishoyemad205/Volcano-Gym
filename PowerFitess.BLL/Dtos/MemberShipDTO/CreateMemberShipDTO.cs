using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MemberShipDTO
{
    public class CreateMemberShipDTO
    {
        [Required]
        public int MemberId { get; set; }

        [Required]
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public int PaymentId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
        public PaymentStatus PaymentStatus { get; set; }


    }
}
