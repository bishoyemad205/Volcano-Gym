using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.MembeDTO
{
    public class CreateMemberRequestDto
    {
       
      public CreateMemberDTO Member { get; set; } = default!;

       public HealthProfileDTo HealthProfile { get; set; } = default!;

       public HealthRecoedDTO HealthRecord { get; set; } = default!;
        
    }
}
