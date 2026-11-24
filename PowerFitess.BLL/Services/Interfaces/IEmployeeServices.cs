using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.EmpolyeeDTo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IEmployeeServices
    {
        Task<Result<IEnumerable<EmployeeDTO>>> GetAllAsync();
        Task<Result<EmployeeDTO>> CreateAsync(CreateEmployeeDTO dto);
        Task<Result<EmployeeDTO>> UpdateAsync(string id, UpdateEmployeeDTO dto);
        Task<Result<bool>> DeleteAsync(string id);
    }
}
