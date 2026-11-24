using Microsoft.EntityFrameworkCore;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class GymUser :BaseEntities
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = default!;
        [Required, MaxLength(100), EmailAddress]
        public string Email { get; set; } = default!;
        [Required, MaxLength(11)]
        [RegularExpression(@"^(010|011|012|015)/d(8)$",
            ErrorMessage = "Egyption Phone Format Only")]
        public string PhoneNumber { get; set; } = default!;

        public string? Photo { get; set; } = default!;
        public DateOnly DateOfBirth{ get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = default!;




    }



    [Owned]
    public class Address
    {

        public int BuildingNumber { get; set; }
        [Required, MaxLength(30)]
        public string City { get; set; }
        [Required, MaxLength(30)]
        public string Street { get; set; } = null!;

    }
}

