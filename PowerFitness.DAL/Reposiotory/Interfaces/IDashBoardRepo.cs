using PowerFitess.BLL.Dtos.DasboardDTO;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Reposiotory.Interfaces
{
    public interface IDashBoardRepo
    {
        Task<int> CountActiveMembersAsync(DateTime today, CancellationToken ct = default);
        Task<int> CountNewMembersAsync(DateTime from, CancellationToken ct = default);
        Task<decimal> RevenueAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<List<DailyRevenue>> RevenueByDayAsync(DateTime from, CancellationToken ct = default);
        Task<List<ToDaySession>> GetTodaySessionsAsync(DateTime today, CancellationToken ct = default);
    }
}
