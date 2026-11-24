using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Attend : BaseEntities
    {
   
        [MaxLength(100)]
        public string? Note { get; set; } = default!;
        public DateTime? CheckinTime { get; set; }
        public AttendsStatus Status { get; set; }
     
       public Booking Booking { get; set; } = default!;
        public int BookingId { get; set; }

    }
}
