using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.ActivityLogDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IActivityLogServices
    {
        Task LogAsync(string kind, string text, string? userId, CancellationToken ct = default);
        Task<Result<PagedResult<ActivityLogDto>>> GetPageAsync(ActivityFilter f, int page, int pageSize, CancellationToken ct = default);
    }
}

