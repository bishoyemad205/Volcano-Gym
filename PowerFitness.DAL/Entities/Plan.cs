using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Plan : BaseEntities 
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int DurationDays { get; set; }
        public Decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Membership> memberships { get; set; } = new HashSet<Membership>();

    }
}
