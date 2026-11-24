using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.MemberShipDTO;
using PowerFitess.BLL.Dtos.SessionDTO;
using PowerFitess.BLL.Services.Classes;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;

namespace PowerFitnes.Controllers
{

    public class MembershipController : BaseContrllers
    {
        private readonly IMemberShipServices memberShipServices;
        private readonly ILogger<MemberShipDto> logger;

        public MembershipController(IMemberShipServices memberShipServices, ILogger<MemberShipDto> logger)
        {
            this.memberShipServices = memberShipServices;
            this.logger = logger;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<MemberShipDto>>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var membership = await memberShipServices.GetAllMemberShipAsync(ct);
            return ToActionResult(membership);
        }
        [HttpGet("{membershipid:int}")]
        [Authorize]
        public async Task<ActionResult<MemberShipDto>> GetMemberShipByIdAsync(int membershipid, CancellationToken ct = default)
        { 
          var session = await memberShipServices.GetByIdAsync(membershipid);
            return ToActionResult(session);
        }
        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<MemberShipDto>> CreateMembershipAsync([FromBody] CreateMemberShipDTO createMemberShipDTO, CancellationToken ct = default)
        {  
            var membership = await memberShipServices.CreateMemberShipAsync(createMemberShipDTO, ct);
            return ToActionResult(membership);
        
        }
        [HttpPut("{membershipId:int}/renew")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<MemberShipDto>> RenewMembershipAsync(RenewMemberShipDto renewMemberShipDto, int membershipId, CancellationToken ct = default)
        {
            var membership = await memberShipServices.ReNewMemberShipAsync(membershipId,renewMemberShipDto, ct);
            return ToActionResult(membership);
        }

        [HttpDelete("{membershipId:int}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<SessionDto>> DeleteSessionAsync([FromRoute] int membershipId, CancellationToken ct = default)
        {
            var membership = await memberShipServices.DeleteAsync(membershipId, ct);
            return ToActionResult(membership);
        }


    }
}
