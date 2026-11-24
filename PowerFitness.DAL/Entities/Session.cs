using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Session :BaseEntities
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [MaxLength(100)]
        public string Description { get; set; } = default!;
        public Duration Duration { get; set; } = default!;
        public string Name { get; set; } = default!;

        public int Capacity { get; set; }
        public SessionType SessionType { get; set; }
        [MaxLength(50)]
        public string Title { get; set; } = default!;
        public Trainer Trainer { get; set; } = default!;
        public int TrainerId { get; set; }
        public Category Category { get; set; } = default!;
        public int CategoryId { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new HashSet<Booking>();

    }
}
