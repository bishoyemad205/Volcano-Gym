using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.CategoryDto;
using PowerFitess.BLL.Services.Interfaces;

namespace PowerFitnes.Controllers
{
   
    public class CategoryController : BaseContrllers
    {
        private readonly ICategoryServices categoryServices;

        public CategoryController(ICategoryServices categoryServices)
        {
            this.categoryServices = categoryServices;
        }

        [HttpGet, Authorize]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll(CancellationToken ct)
        {
            var result = await categoryServices.GetAllAsync(ct);
            return ToActionResult(result);
        } 

        [HttpPost, Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto, CancellationToken ct)
        {
           var result =  await categoryServices.CreateAsync(dto, ct);
            return ToActionResult(result);
        }

        [HttpPut("{id:int}"), Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CreateCategoryDto dto, CancellationToken ct)
        {
             var result = await categoryServices.UpdateAsync(id, dto, ct);
            return ToActionResult(result);
        }

        [HttpDelete("{id:int}"), Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<bool>> Delete(int id, CancellationToken ct)
        {
            var result = await categoryServices.DeleteAsync(id, ct);
            return ToActionResult(result);
        } 
    }
}
