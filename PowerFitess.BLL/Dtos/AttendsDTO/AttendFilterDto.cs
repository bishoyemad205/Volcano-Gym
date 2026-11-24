using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.AttendsDTO
{
    public class AttendFilterDto
    {
        public DateOnly? Date { get; set; }

        public AttendsStatus? Status { get; set; }

        public string? MemberName { get; set; }
    }
}
