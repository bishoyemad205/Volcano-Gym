using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.BookingDTO
{
    public class CreatePublicBookDto
    {
        public int MemberId { get; set; }

        public int SessionId { get; set; }
        public int TrainerId { get; set; }
        public TrainerAvailability? TrainerAvailability { get; set; }
        public int Categoryid { get; set; }

        public DateTime StartDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly ToTime { get; set; }
        public Duration Duration { get; set; }

    }
}
