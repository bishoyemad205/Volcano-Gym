using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MembeDTO
{
    public class CreateMemberDTO
    {
      

        [Required, MaxLength(50)]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email Is Required"), MaxLength(100), EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = default!;

        [Required, MaxLength(11)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$",
            ErrorMessage = "Egyption Phone Format Only")]
        public string PhoneNumber { get; set; } = default!;

        public string Goal { get; set; } = default!;

        public string? Photo { get; set; } = default!;
        public DateOnly DateOfBirthDay { get; set; }
        public string Gender { get; set; } = default!;

        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; } = default!;
        public int BuildingNumber { get; set; } = default!;


    }
}
