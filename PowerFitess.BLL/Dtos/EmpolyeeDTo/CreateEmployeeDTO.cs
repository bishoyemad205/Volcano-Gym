using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.EmpolyeeDTo
{
    public class CreateEmployeeDTO
    {
        public string DisplayName { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string Password { get; set; } = default!;
        public List<string> Roles { get; set; } = new();   // "Admin", "Receptionist"...
    }
}
