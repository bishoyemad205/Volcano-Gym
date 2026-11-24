using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.GoalDto;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class GoalServices : IGoalServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public GoalServices(IunitOfWork UnitOfWork , IMapper mapper)
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result<GoalDTO>> CreateAsync(int memberId, CreateGoalDto dto, CancellationToken ct = default)
        {
            var member = await unitOfWork
             .GetRepository<Member>()
             .GetByIdAsync(memberId, ct);

            if (member is null)
                return Result<GoalDTO>.NotFound(default!, "Member not found");

            var goal = mapper.Map<Goal>(dto);

            goal.MemberId = memberId;

             unitOfWork.GetRepository<Goal>().Add(goal);

            await unitOfWork.CompleteAysnc();

            var goalDto = mapper.Map<GoalDTO>(goal);

            return Result<GoalDTO>.ok(goalDto);
        }

        public async Task<Result<bool>> DeleteAsync(int id, CancellationToken ct = default)
        {
            var goal = await unitOfWork.GetRepository<Goal>().GetByIdAsync(id, ct);

            if (goal is null)
                return Result<bool>.NotFound(false, "Goal not found");

            unitOfWork.GetRepository<Goal>().Delete(id);

            await unitOfWork.CompleteAysnc();

            return Result<bool>.ok(true);
        }

        public async Task<Result<IEnumerable<GoalDTO>>> GetByMemberAsync(int memberId, CancellationToken ct = default)
        {

            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null)
                return Result<IEnumerable<GoalDTO>>.NotFound(default!, "Member not found");

            var all = await unitOfWork.GetRepository<Goal>().GetAllAsync(false, ct);

            var goals = all.Where(g => g.MemberId == memberId).ToList();

            var goalsDto = mapper.Map<IEnumerable<GoalDTO>>(goals);

            return Result<IEnumerable<GoalDTO>>.ok(goalsDto);
        }
        

        public async Task<Result<GoalDTO>> UpdateAsync(int id, CreateGoalDto dto, CancellationToken ct = default)
        {
            var goal = await unitOfWork.GetRepository<Goal>().GetByIdAsync(id, ct);

            if (goal is null)
                return Result<GoalDTO>.NotFound(default!, "Goal not found");

            mapper.Map(dto, goal);

            unitOfWork.GetRepository<Goal>().UpDate(goal);

            await unitOfWork.CompleteAysnc();

            var goalDto = mapper.Map<GoalDTO>(goal);

            return Result<GoalDTO>.ok(goalDto);
        }
    }
}
