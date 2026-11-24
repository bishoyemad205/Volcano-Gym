using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    [Owned]
    public class DailyRevenue
    {
        public DailyRevenue(DateOnly Day , decimal Amount)
        {
            this.Day = Day;
            this.Amount = Amount;
        }
        public DateOnly Day { get; set; }
        public decimal Amount { get; set; }
    }

 
}
