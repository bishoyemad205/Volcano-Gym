using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }
        public DateTime HiringDate { get; set; }
        public TrainerAvailability ?TrainerAvailability { get; set; }
        public Session session { get; set; } = default!;
        public ICollection<Category> categories { get; set; } = new HashSet<Category>();
     



    }


    public class TrainerAvailability : BaseEntities
    {
        public int TrainerId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly FromTime { get; set; }
        public TimeOnly ToTime { get; set; }
    }
}

