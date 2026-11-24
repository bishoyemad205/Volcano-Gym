using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.DasboardDTO
{
    
    public class ToDaySession
    {
        private readonly DateTime start;
        private readonly int booked;

        public ToDaySession(string Title, string TrainerName, DateTime Start, int Booked, int Capacity )
        {
            this.Title = Title;
            this.TrainerName = TrainerName;
            this.Start = Start;
            this.Booked = Booked;
            this.Capacity = Capacity;
      

        }
       public string Title { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public int Booked { get; set; }
        public int Capacity { get; set; }
    }
}
