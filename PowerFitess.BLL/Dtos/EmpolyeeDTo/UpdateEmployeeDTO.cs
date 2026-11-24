using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.EmpolyeeDTo
{
    public class UpdateEmployeeDTO
    {
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
