using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.EmpolyeeDTo
{
    public record EmployeeDTO
    (
          string Id,
        string DisplayName,
         string UserName,
       string Email,
        string? PhoneNumber,
       IEnumerable<string> Roles    
    );
    

    
}
