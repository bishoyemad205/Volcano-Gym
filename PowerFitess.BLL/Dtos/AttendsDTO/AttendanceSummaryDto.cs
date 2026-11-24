using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.AttendsDTO
{
    public class AttendanceSummaryDto
    {
        public int Booked { get; set; }

        public int Present { get; set; }

        public int Late { get; set; }

        public int Absent { get; set; }

        public int Pending { get; set; }
    }
}
