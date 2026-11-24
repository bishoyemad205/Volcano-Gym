using PowerFitess.BLL.Common;
using PowerFitess.BLL.Services.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IRolesServices
    {
        Task<Result<IEnumerable<RolesDto>>> GetAllAsync();
        Task<Result<RolesDto>> CreateAsync(string name);
        Task<Result<bool>> DeleteAsync(string id);

    }
}
