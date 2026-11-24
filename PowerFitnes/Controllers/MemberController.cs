using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{

    public class MemberController : BaseContrllers
    {
        private readonly IMemberServices memberServices;
        private readonly ILogger<MemberDTO> logger;

        public MemberController(IMemberServices memberServices, ILogger<MemberDTO> logger)
        {
            this.memberServices = memberServices;
            this.logger = logger;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var member = await memberServices.GetAllAsync(ct);
            return ToActionResult(member);
        }
        [HttpGet("{memberid:int}")]
        [Authorize]
        public async Task<ActionResult<MemberDTO>> GetMemberByIdAsync(int memberid, CancellationToken ct = default)
        { 
          var memer = await memberServices.GetMemberByIdAsync(memberid, ct);
            return ToActionResult(memer);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<MemberDTO>> CreateMemberAsync(CreateMemberRequestDto createMemberRequestDto, CancellationToken ct = default)
        {
            var member = await memberServices.CreateMemberAsync(createMemberRequestDto.Member , createMemberRequestDto.HealthProfile, createMemberRequestDto.HealthRecord, ct);
            return ToActionResult(member);
        }

        [HttpGet("{memberid:int}/HealthProfile")]
        [Authorize]
        public async Task<ActionResult<HealthProfileDTo>> GetMemberHealthProfileAsync( int memberid, CancellationToken ct = default)
        {
            var member = await memberServices.GetMemberHealthProfile( memberid, ct);
            return ToActionResult(member);
        }

        [HttpGet("{memberid:int}/HealthRecord")]
        [Authorize]
        public async Task<ActionResult<HealthRecoedDTO>> GetMemberHealthRecoedeAsync(int memberid, CancellationToken ct = default)
        {
            var member = await memberServices.GetMemberHealthRecordAsync(memberid, ct);
            return ToActionResult(member);
        }
        [HttpDelete("{memberid:int}")]
        [Authorize]
        public async Task<ActionResult<MemberDTO>> DeleteMemberAsync(int memberid, CancellationToken ct = default)
        {
            var member = await memberServices.DeleteMemberById(memberid, ct);
            return ToActionResult(member);
        }

        [HttpPut("{memberid:int}")]
        [Authorize]
        public async Task<ActionResult<MemberDTO>> UpDateMemberAsync(int memberid, [FromBody] UpDateMemberDTO upDateMemberDTO, CancellationToken ct = default)
        {
            var member = await memberServices.UpDateMemberAsync(memberid, upDateMemberDTO, ct);
            return ToActionResult(member);
        }


    }
}
