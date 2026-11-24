using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using PowerFitess.BLL.Dtos.ActivityLogDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{

    public class AcitivityController : BaseContrllers
    {
        private readonly IActivityLogServices activityLogServices;

        public AcitivityController(IActivityLogServices activityLogServices)
        {
            this.activityLogServices = activityLogServices;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<PagedResult<ActivityLogDto>>> GetPageAsync([FromQuery] ActivityFilter f, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
        {
            var result = await activityLogServices.GetPageAsync(
                f,
                page,
                pageSize,
                ct
            );

            return ToActionResult(result);
        }
    }
}
