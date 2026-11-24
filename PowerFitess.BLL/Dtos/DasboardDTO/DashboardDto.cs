using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.DasboardDTO
{
    public record DashboardDto(
     int ActiveMembers,
     int NewMembersLast30Days,
     int SessionsToday ,
     int FinishedSessionsToday,
     int BookedSpotsToday,
     int TotalSpotsToday,
     decimal RevenueLast30Days,
     decimal RevenuePrevious30Days,
     IEnumerable<TodaySessionDTO> TodaySessions,
     IEnumerable<DailyRevenueDTO> RevenueLast7Days 
         
    );
}
