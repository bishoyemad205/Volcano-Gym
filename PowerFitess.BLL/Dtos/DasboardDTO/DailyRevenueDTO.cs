using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.DasboardDTO
{
    public record DailyRevenueDTO
    (
       DateOnly Day,
      decimal Amount
    );
   
}
