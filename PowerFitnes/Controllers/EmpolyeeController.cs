using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.EmpolyeeDTo;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
    
    public class EmpolyeeController : BaseContrllers
    {
        private readonly IEmployeeServices employeeServices;

        public EmpolyeeController(IEmployeeServices employeeServices)
        {
            this.employeeServices = employeeServices;
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<EmployeeDTO>> CreateEmpolyeeAsync([FromBody]CreateEmployeeDTO createEmployeeDTO)
        { 
          var create  = await employeeServices.CreateAsync(createEmployeeDTO);
            return ToActionResult(create);
        
        }
        /// 


        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<IEnumerable<EmployeeDTO>>> GetAllEmpolyeeAsync()
        {
            var create = await employeeServices.GetAllAsync();
            return ToActionResult(create);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<EmployeeDTO>> UpDateEmpolyeeAsync([FromRoute]string id ,[FromBody] UpdateEmployeeDTO updateEmployeeDTO)
        {
            var create = await employeeServices.UpdateAsync(id , updateEmployeeDTO);
            return ToActionResult(create);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<bool>> DeleteEmpolyeeAsync([FromRoute] string id)
        {
            var create = await employeeServices.DeleteAsync(id);
            return ToActionResult(create);
        }

    }
}
