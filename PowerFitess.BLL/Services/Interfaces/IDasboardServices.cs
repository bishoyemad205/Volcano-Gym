using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.DasboardDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IDasboardServices
    {
       Task<Result<DashboardDto>> GetAsync(CancellationToken ct = default);

    }
}
