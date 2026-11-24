using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.SessionDTO
{
    public class SessionDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [MaxLength(100)]
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public SessionType SessionType { get; set; } = default!;
        [MaxLength(50)]
        public string Title { get; set; } = default!;
        public int TrainerId { get; set; }
        public string TrainerName { get; set; } = default!;
        public string Category { get; set; } = default!;
        public int CategoryId { get; set; }

        public int Id { get; set; }

    
    }
}
