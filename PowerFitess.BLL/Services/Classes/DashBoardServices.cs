using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.DasboardDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class DashBoardServices : IDasboardServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IDashBoardRepo dashBoardRepo;
        private readonly IMapper mapper;

        public DashBoardServices(IunitOfWork UnitOfWork , IDashBoardRepo dashBoardRepo,IMapper mapper)
        {
            unitOfWork = UnitOfWork;
            this.dashBoardRepo = dashBoardRepo;
            this.mapper = mapper;
        }
        public async Task<Result<DashboardDto>> GetAsync(CancellationToken ct = default)
        {
            var today = DateTime.Today;

            var from = today.AddDays(-29);
            var to = today.AddDays(1);

            var previousFrom = from.AddDays(-30);
            var previousTo = from;

            var repo = dashBoardRepo;

            var activeMembers = await repo.CountActiveMembersAsync(today, ct);

            var newMembers = await repo.CountNewMembersAsync(from, ct);

            var todaySessions = await repo.GetTodaySessionsAsync(today, ct);

            var revenueLast30Days = await repo.RevenueAsync(from, to, ct);

            var revenuePrevious30Days = await repo.RevenueAsync(previousFrom, previousTo, ct);

            var revenueLast7Days = await repo.RevenueByDayAsync(today.AddDays(-6), ct);
            var dashboardData = new
            {
                ActiveMembers = activeMembers,
                NewMembersLast30Days = newMembers,

                SessionsToday = todaySessions.Count,

                FinishedSessionsToday = todaySessions.Count(s => s.Start < DateTime.Now),


                BookedSpotsToday = todaySessions.Sum(s => s.Booked),

                TotalSpotsToday = todaySessions.Sum(s => s.Capacity),

                RevenueLast30Days = revenueLast30Days,
                RevenuePrevious30Days = revenuePrevious30Days,

                TodaySessions = todaySessions,

                RevenueLast7Days = revenueLast7Days
            };



            var dashboardDto = mapper.Map<DashboardDto>(dashboardData);

            return Result<DashboardDto>.ok(dashboardDto);
        }
    }
    
}
