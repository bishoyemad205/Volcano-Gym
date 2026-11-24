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
    public class CreateSessionDto
    {
        public DateTime StartDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public DateTime EndDate { get; set; }
        [MaxLength(100)]
        public string Description { get; set; } = null!;
        public Duration Duration { get; set; } = default!;
        public string Name { get; set; } = default!;

        public int Capacity { get; set; }
        public SessionType SessionType { get; set; } = default!;
        [MaxLength(50)]
        public string Title { get; set; } = default!;
        public int TrainerId { get; set; }
        public int CategoryId { get; set; }
    }
}
