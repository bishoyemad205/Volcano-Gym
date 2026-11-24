using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.PlanDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IPlanServices
    {
        Task<Result<IEnumerable<PlanDto>>> GetAllAsync(CancellationToken ct = default);
        Task<Result<PlanDto>> GetPlanById(int PlanId, CancellationToken ct = default);
        Task<Result<PlanDto>> CreatPlanAsync(CreatePlanDto createPlanDto, CancellationToken ct = default);
        Task<Result<PlanDto>> UpDatePlanAsync(int planId, UpDatePlanDto upDatePlanDto,CancellationToken ct = default);
        Task<Result> TogglePlanStatusAsync(int id, CancellationToken ct = default);
    }
}
