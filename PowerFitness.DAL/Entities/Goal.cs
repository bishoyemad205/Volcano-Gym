using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class Goal :BaseEntities
    {
        [Required, MaxLength(50)]
        public string GoalName { get; set; } = default!;

        [MaxLength(500)]
        public string Note { get; set; } = default!;
        public int MemberId { get; set; }

        public Member member { get; set; } = null!;
    }
}
