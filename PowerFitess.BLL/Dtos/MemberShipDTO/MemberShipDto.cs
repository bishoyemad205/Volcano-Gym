using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MemberShipDTO
{
    public class MemberShipDto
    {
        public int Id { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;

        public string Description { get; set; } = default!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = default!;

        public int MemberId { get; set; }

        public int PlanId { get; set; }
        public int DurationDays { get; set; }
    }
}
