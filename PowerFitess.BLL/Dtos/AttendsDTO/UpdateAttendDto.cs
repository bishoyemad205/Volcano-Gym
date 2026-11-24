using PowerFitness.DAL.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.AttendsDTO
{
    public class UpdateAttendDto
    {
        public AttendsStatus Status { get; set; }

        public string? Note { get; set; }
    }
}
