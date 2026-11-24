using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.CategoryDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface ICategoryServices
    {
        Task<Result<IEnumerable<CategoryDto>>> GetAllAsync(CancellationToken ct = default);
        Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default);
        Task<Result<CategoryDto>> UpdateAsync(int id, CreateCategoryDto dto, CancellationToken ct = default);
        Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default);
    }
}
