using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.GoalDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IGoalServices
    {
        Task<Result<IEnumerable<GoalDTO>>> GetByMemberAsync(int memberId, CancellationToken ct = default);
        Task<Result<GoalDTO>> CreateAsync(int memberId, CreateGoalDto dto, CancellationToken ct = default);
        Task<Result<GoalDTO>> UpdateAsync(int id, CreateGoalDto dto, CancellationToken ct = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
