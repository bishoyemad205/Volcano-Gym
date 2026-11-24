using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.PlanDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{

    public class PlanController : BaseContrllers
    {
        private readonly IPlanServices planServices;
        private readonly ILogger<PlanController> logger;

        public PlanController(IPlanServices planServices, ILogger<PlanController> logger)
        {
            this.planServices = planServices;
            this.logger = logger;

        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<PlanDto>>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plan = await planServices.GetAllAsync(ct);
            return ToActionResult(plan);

        }
        [HttpGet("{planid:int}")]
        [Authorize]
        public async Task<ActionResult<PlanDto>> GetPlanByIdAsync(int planid,CancellationToken ct = default)
        {
            var plan = await planServices.GetPlanById(planid,ct);
            return ToActionResult(plan);

        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<PlanDto>>CreatePlanAsync([FromBody] CreatePlanDto createPlanDto, CancellationToken ct = default)
        {
            var plan = await planServices.CreatPlanAsync(createPlanDto, ct);
            return ToActionResult(plan);

        }

        [HttpPut("{planid:int}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<PlanDto>> UpDatePlanAsync([FromBody] UpDatePlanDto upDatePlanDto, [FromRoute] int planid, CancellationToken ct = default)
        {
            var plan = await planServices.UpDatePlanAsync(planid,upDatePlanDto, ct);
            return ToActionResult(plan);

        }

        [HttpPatch("{planid:int}/toggle-status")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<PlanDto>> TogglePlanStatusAsync([FromRoute] int planid, CancellationToken ct = default)
        {
            var plan = await planServices.TogglePlanStatusAsync(planid, ct);
            return ToActionResult(plan);

        }


    }
}
