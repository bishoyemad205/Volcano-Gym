using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.AttendsDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Reposiotory.Class;

namespace PowerFitnes.Controllers
{
  
    public class AttendController : BaseContrllers
    {
        private readonly IAttendsServices attendsServices;

        public AttendController(IAttendsServices attendsServices)
        {
            this.attendsServices = attendsServices;
        }
        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<IEnumerable<AttendsDto>>> GetAllAttend(CancellationToken ct = default)
        { 
         var attend = await attendsServices.GetAllAsync(ct);
            return ToActionResult(attend);
        }

        [HttpGet("{attendid}")]
        [Authorize]
        public async Task<ActionResult<AttendsDto>>GetAttendByIdAsync ( int attendid,CancellationToken ct = default)
        {
            var attend = await attendsServices.GetAttendsByIdAsync(attendid, ct);
            return ToActionResult(attend);
        }

        [HttpGet("by-date")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<IEnumerable<AttendsDto>>>GetAttendByDateAsync([FromQuery] DateOnly date, CancellationToken ct = default)
        {
            var attend = await attendsServices.GetAttendanceByDateAsync(date, ct);
            return ToActionResult(attend);
        }

        [HttpPut("{attendid:int}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<AttendsDto>> UpDateAttendAsync([FromRoute]int attendid,[FromBody] UpdateAttendDto updateAttendDto, CancellationToken ct = default)
        {
            var attend = await attendsServices.UpDateAttendAsync(updateAttendDto, attendid, ct);
            return ToActionResult(attend);
        }

        [HttpGet("filter")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<IEnumerable<AttendsDto>>> FilterAttendByBook([FromBody]AttendFilterDto attendFilterDto, CancellationToken ct = default)
        {
            var attend = await attendsServices.FilterAttendByBook(attendFilterDto, ct);
            return ToActionResult(attend);
        }

        [HttpPatch("{attendid:int}/mark-attended")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<AttendsDto>> MarkAttendesAsync([FromRoute] int attendid, CancellationToken ct = default)
        {
            var attend = await attendsServices.MarkAttendesAsync(attendid, ct);
            return ToActionResult(attend);
        }





    }
}
