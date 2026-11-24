using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Booking : BaseEntities
    {
        public DateTime CancelledAt { get; set; }
        public string BookedBy { get; set; } = default!;
        public BookingStatus Status { get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public Session Session { get; set; } = default!;
        public int SessionId { get; set; }
        public Attend Attend { get; set; } = default!;
        public ICollection<Payment> payments { get; set; } = new HashSet<Payment>();
        

    }
}
