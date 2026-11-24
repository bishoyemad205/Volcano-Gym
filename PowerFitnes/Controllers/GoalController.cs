using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.GoalDto;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
 
    public class GoalController : BaseContrllers
    {
        private readonly IGoalServices goalServices;

        public GoalController(IGoalServices goalServices)
        {
            this.goalServices = goalServices;
        }

        [HttpGet("member/{memberId:int}")]
        public async Task<ActionResult<IEnumerable<GoalDTO>>> GetByMemberAsync(int memberId, CancellationToken ct = default)
        {
            var result = await goalServices.GetByMemberAsync(memberId, ct);

            return ToActionResult(result);
        }

        [HttpPost("member/{memberId:int}")]
        public async Task<ActionResult<GoalDTO>> CreateAsync(int memberId, [FromBody] CreateGoalDto dto, CancellationToken ct = default)
        {
            var result = await goalServices.CreateAsync(memberId, dto, ct);

            return ToActionResult(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<GoalDTO>> UpdateAsync(int id, [FromBody] CreateGoalDto dto, CancellationToken ct = default)
        {
            var result = await goalServices.UpdateAsync(id, dto, ct);

            return ToActionResult(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var result = await goalServices.DeleteAsync(id, ct);

            return ToActionResult(result);
        }


    }
}
