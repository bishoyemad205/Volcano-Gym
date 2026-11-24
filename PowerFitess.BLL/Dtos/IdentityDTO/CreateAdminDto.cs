using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.IdentityDTO
{
    public class CreateAdminDto
    {
        [Required]
        public string DisplayName { get; set; } = default!;
        public string UserName { get; set; } = default!;

        [Required, EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string PhoneNumber { get; set; } = default!;

        [Required, MinLength(8)]
        public string Password { get; set; } = default!;
    }
}
