using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.CategoryDto
{
    public record CategoryDto
    (int Id, string CategoryName, int TrainersCount, int SessionsCount);

    public class CreateCategoryDto
    {
        [Required, MaxLength(50)]
        public string CategoryName { get; set; } = default!;
    }
}
