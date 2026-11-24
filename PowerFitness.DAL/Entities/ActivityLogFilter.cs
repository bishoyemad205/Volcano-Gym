using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class ActivityLogFilter
    {
        public string? Kind { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }
}
