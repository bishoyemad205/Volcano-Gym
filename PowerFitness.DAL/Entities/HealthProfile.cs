using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class HealthProfile : BaseEntities
    {
        public BloodType BloodType { get; set; } 
        public string? Injuries { get; set; }
        [MaxLength(500)]
        public string? Note { get; set; }
        public Member member { get; set; } = default!;
        public int Memberid { get; set; }
    }
}
