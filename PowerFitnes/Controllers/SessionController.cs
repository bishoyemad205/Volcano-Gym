using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.IdentityDTO;
using PowerFitess.BLL.Dtos.SessionDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{

    public class SessionController : BaseContrllers
    {
        private readonly ISessionServices sessionServices;
        private readonly ILogger<SessionDto> logger;

        public SessionController(ISessionServices sessionServices , ILogger<SessionDto>logger)
        {
            this.sessionServices = sessionServices;
            this.logger = logger;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<SessionDto>>> GetAllSessionAsync(CancellationToken ct = default)
        { 
          var session = await sessionServices.GetAllSessionAsync(ct);
            return ToActionResult(session);
        }
        [HttpGet("{sessionid:int}")]
        [Authorize]
        public async Task<ActionResult<SessionDto>> GetSessionByIdAsync(int sessionid, CancellationToken ct = default)
        { 
          var session = await sessionServices.GetSessionById(sessionid,ct);
            return ToActionResult(session);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<SessionDto>> CreateSessionAsync(CreateSessionDto createSessionDto, CancellationToken ct = default)
        {
            var session = await sessionServices.CreateSessionAsnc(createSessionDto, ct);
            return ToActionResult(session);
        }

        [HttpPut("{sessionid:int}")]
        [Authorize]
        public async Task<ActionResult<SessionDto>> UpDateSessionAsync([FromBody] UpDateSessionDto upDateSessionDto, [FromRoute]  int sessionid, CancellationToken ct = default)
        {
            var session = await sessionServices.UpDateSessionAsync(upDateSessionDto,sessionid, ct);
            return ToActionResult(session);
        }
        [HttpDelete("{sessionid:int}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<SessionDto>> DeleteSessionAsync( [FromRoute] int sessionid, CancellationToken ct = default)
        {
            var session = await sessionServices.DeleteAsync( sessionid, ct);
            return ToActionResult(session);
        }
    }
}
