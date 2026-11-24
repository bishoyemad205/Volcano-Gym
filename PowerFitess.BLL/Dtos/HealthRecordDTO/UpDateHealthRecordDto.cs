using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.HealthRecordDTO
{
    public class UpDateHealthRecordDto
    {
        [Required, MaxLength(500)]
        public string? Note { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public decimal MeasuredAt { get; set; }
        public decimal BodyFatPercentage { get; set; }
    }
}
