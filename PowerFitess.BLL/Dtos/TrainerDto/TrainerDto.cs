using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.TrainerDto
{
    public class TrainerDto
    {
        public int Id { get; set; }
        public string? Photo { get; set; }
        public string TrainerName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; } = default!;
      
        public Specialties Specialties { get; set; }
        public DateTime HiringDate { get; set; }
        public TrainerAvailability? TrainerAvailability { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string BuildingNumber { get; set; } = default!;
       




















    }
}
