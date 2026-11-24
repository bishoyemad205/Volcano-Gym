using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.CategoryDto;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class CategoryServices : ICategoryServices
    {
        private readonly IunitOfWork unitOfWork;

        public CategoryServices(IunitOfWork UnitOfWork)
        {
            unitOfWork = UnitOfWork;
        }
        public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto, CancellationToken ct = default)
        {
            var name = dto.CategoryName.Trim();
            var repo = unitOfWork.GetRepository<Category>();
            if (await repo.AnyAsync(c => c.CategoryName == name, ct))
                return Result<CategoryDto>.Fail(default!, "Category already exists");

            var cat = new Category { CategoryName = name, CreateAt = DateTime.Now };
            repo.Add(cat);
            await unitOfWork.CompleteAysnc();
            return Result<CategoryDto>.ok(new CategoryDto(cat.Id, cat.CategoryName, 0, 0));
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var cat = await unitOfWork.GetRepository<Category>().GetByIdAsync(id, ct);
            if (cat is null) return Result<bool>.NotFound(false, "Category not found");

            if (await unitOfWork.GetRepository<Session>().AnyAsync(s => s.CategoryId == id, ct))
                return Result<bool>.Fail(false, "Category has sessions. Remove or move them first.");

            await unitOfWork.GetRepository<Category>().Delete(id);
            await unitOfWork.CompleteAysnc();
            return Result<bool>.ok(true);
        }

        public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var cats = await unitOfWork.GetRepository<Category>().GetAllAsync(false, ct);
         
            var list = cats.Select(c => new CategoryDto(c.Id, c.CategoryName, c.trainers.Count, c.sessions.Count));
            return Result<IEnumerable<CategoryDto>>.ok(list);
        }

        public async Task<Result<CategoryDto>> UpdateAsync(int id, CreateCategoryDto dto, CancellationToken ct = default)
        {
            var repo = unitOfWork.GetRepository<Category>();
            var cat = await repo.GetByIdAsync(id, ct);
            if (cat is null) return Result<CategoryDto>.NotFound(default!, "Category not found");

            var name = dto.CategoryName.Trim();
            if (await repo.AnyAsync(c => c.CategoryName == name && c.Id != id, ct))
                return Result<CategoryDto>.Fail(default!, "Category already exists");

            cat.CategoryName = name;
            cat.UpdateAt = DateTime.Now;
            repo.UpDate(cat);
            await unitOfWork.CompleteAysnc();
            return Result<CategoryDto>.ok(new CategoryDto(cat.Id, cat.CategoryName, 0, 0));
        }
    }
}
