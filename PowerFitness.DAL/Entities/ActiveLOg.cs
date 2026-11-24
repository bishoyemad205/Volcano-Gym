using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Entities
{
    public class ActiveLOg : BaseEntities
    {
        [Required, MaxLength(30)] public string Kind { get; set; } = default!;
        [Required, MaxLength(300)] public string Text { get; set; } = default!;
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
