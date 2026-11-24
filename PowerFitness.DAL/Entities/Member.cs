using powerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Member:GymUser
    {
        
        public ICollection<Goal> Goals { get; set; } = new HashSet<Goal>();
        public ICollection<HealthRecord> HealthRecords { get; set; } = new HashSet<HealthRecord>();
        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
        public ICollection<Booking> bookings { get; set; } = new HashSet<Booking>(); 


        public HealthProfile HealthProfile { get; set; } = default!;   

    }
}
