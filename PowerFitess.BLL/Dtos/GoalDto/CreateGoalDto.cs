using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.GoalDto
{
    public class CreateGoalDto
    {
        [Required, MaxLength(50)]
        public string GoalName { get; set; } = default!;
        [MaxLength(500)] 
        public string? Note { get; set; }
    }
    public record GoalDTO(int Id, int MemberId, string GoalName, string? Note, DateTime CreatedAt);



}
