using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.DasboardDTO;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
   
    public class DashBoardController : BaseContrllers
    {
        private readonly IDasboardServices dasboardServices;

        public DashBoardController(IDasboardServices dasboardServices)
        {
            this.dasboardServices = dasboardServices;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<DashboardDto>> GetAllAsync(CancellationToken ct = default)
        { 
          var get = await dasboardServices.GetAsync(ct);
            return ToActionResult(get);
        }

    }
}
