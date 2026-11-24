using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Services.Classes;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
  
    public class RolesController : BaseContrllers
    {
        private readonly IRolesServices rolesServices;

        public RolesController(IRolesServices rolesServices)
        {
            this.rolesServices = rolesServices;
        }

        [HttpPost]
        [Authorize(Roles =("SuperAdmin"))]
        public async Task<ActionResult<RolesDto>> CreateAsync(string name)
        { 
          var  create = await rolesServices.CreateAsync(name);
            return ToActionResult(create);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = ("SuperAdmin"))]
        public async Task<ActionResult<bool>> DeleteAsync(string id)
        {
            var create = await rolesServices.DeleteAsync(id);
            return ToActionResult(create);
        }

        [HttpGet]
        [Authorize(Roles = ("SuperAdmin"))]
        public async Task<ActionResult<IEnumerable<RolesDto>>> GetAllAsynnc()
        {
            var create = await rolesServices.GetAllAsync();
            return ToActionResult(create);
        }
    }
}
