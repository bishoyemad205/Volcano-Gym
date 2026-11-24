using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.HealthRecordDTO
{
    public class CreateHealthRecordDTO
    {
        [Required, MaxLength(500)]
        public string? Note { get; set; }
        public Decimal Height { get; set; }
        public Decimal Weight { get; set; }
        public Decimal MeasuredAt { get; set; }
        public decimal BodyFatPercentage { get; set; }
        public int memberId { get; set; }
    }
}
