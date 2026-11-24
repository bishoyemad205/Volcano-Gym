using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Category :BaseEntities
    {
        public string CategoryName { get; set; } = default!;
        public ICollection<Trainer> trainers { get; set; } = new HashSet<Trainer>();
        public ICollection<Session> sessions { get; set; } = new HashSet<Session>();


    }
}
