using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.HealthProfileDTO
{
    public class CreateHealthProfileDTO
    {
        public BloodType BloodType { get; set; }
        public string? Injuries { get; set; }
        [MaxLength(500)]
        public string? Note { get; set; }
    }
}
