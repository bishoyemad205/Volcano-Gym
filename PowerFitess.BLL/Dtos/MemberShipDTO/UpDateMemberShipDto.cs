using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MemberShipDTO
{
    public class UpDateMemberShipDto
    {
        public int MemberId { get; set; } 
        public int PlanId { get; set; }

        public string Description { get; set; } = default!;
    }
}
