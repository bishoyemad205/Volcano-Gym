using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.ActivityLogDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PowerFitess.BLL.Services.Classes
{
    public class ActivityLogServices : IActivityLogServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IActiveLogRepo activeLogRepo;
        private readonly IMapper mapper;

        public ActivityLogServices(IunitOfWork UnitOfWork ,IActiveLogRepo activeLogRepo , IMapper mapper)
        {
            unitOfWork = UnitOfWork;
            this.activeLogRepo = activeLogRepo;
            this.mapper = mapper;
        }
        public async Task<Result<PagedResult<ActivityLogDto>>> GetPageAsync(ActivityFilter f, int page, int pageSize, CancellationToken ct = default)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var dalFilter = new ActivityLogFilter
            {
                Kind = f.Kind,
                UserId = f.UserId,
                From = f.From,
                To = f.To
            };

            var (items, total) = await activeLogRepo.GetPageAsync(dalFilter, page, pageSize, ct);

            var dtos = items.Select(a => new ActivityLogDto(a.Id, a.Kind, a.Text, a.UserId, a.CreateAt)).ToList();
            return Result<PagedResult<ActivityLogDto>>.ok(new PagedResult<ActivityLogDto>(dtos, total, page, pageSize));
        }

        



        public async Task LogAsync(string kind, string text, string? userId, CancellationToken ct = default)
        {
            var repo = unitOfWork.GetRepository<ActiveLOg>();
            repo.Add(new ActiveLOg
            {
                Kind = kind,
                Text = text,
                UserId = userId,
                CreateAt = DateTime.Now
            });
            await unitOfWork.CompleteAysnc();

        }
    }
}
