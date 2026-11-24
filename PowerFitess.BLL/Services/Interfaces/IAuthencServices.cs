using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.IdentityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IAuthencServices
    {
        Task<Result<AdminDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default);
        
    }
}
