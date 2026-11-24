using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace powerFitness.DAL.Entities
{
    public class HealthRecord : BaseEntities
    {
        [Required , MaxLength(500)]
        public string? Note{get; set;}
        public Decimal Height {get; set;} 
        public Decimal Weight { get; set;}
        public Decimal MeasuredAt {get; set;}
        public decimal BodyFatPercentage { get; set;}
        public Member member { get; set; } = default!;    
        public int memberId { get; set; }

    }
    
}
