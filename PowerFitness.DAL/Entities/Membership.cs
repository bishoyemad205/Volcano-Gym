using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Membership :BaseEntities
    {
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; }

        [NotMapped]
        public string Status => IsActive ? "Active" : "Expired";
        public bool IsActive => StartDate <= DateTime.Now && EndDate > DateTime.Now;
        public string Description { get; set; } = default!;

        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public ICollection<Payment> payments { get; set; } = new HashSet<Payment>();

        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }
        public bool IsCancelled { get; set; }
        public DateTime? CancelledAt { get; set; }
    }
}
