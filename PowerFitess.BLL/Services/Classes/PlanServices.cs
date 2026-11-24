using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Dtos.PlanDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IPlanRepo planRepo;

        public PlanServices(IunitOfWork UnitOfWork , IMapper mapper , IPlanRepo planRepo)
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
            this.planRepo = planRepo;
        }

        public async Task<Result<PlanDto>> CreatPlanAsync(CreatePlanDto createPlanDto, CancellationToken ct = default)
        {
            var repo = unitOfWork.GetRepository<Plan>();

     
            if (string.IsNullOrWhiteSpace(createPlanDto.Name))
            {
                return Result<PlanDto>.Fail(default!, "Plan Name Is Required");
            }

    
            if (await repo.AnyAsync(p => p.Name == createPlanDto.Name))
            {
                return Result<PlanDto>.Fail(default!, "Plan Name Already Exists");
            }

           
            if (createPlanDto.Price <= 0)
            {
                return Result<PlanDto>.Fail(default!, "Price must be greater than zero");
            }

     
            if (createPlanDto.DurationDays <= 0)
            {
                return Result<PlanDto>.Fail(default!, "Duration must be greater than zero");
            }

       
            var plan = mapper.Map<Plan>(createPlanDto);

       
            repo.Add(plan);

         
            var affectedRows = await unitOfWork.CompleteAysnc();

            if (affectedRows <= 0)
            {
                return Result<PlanDto>.Fail(default!, "Failed to create plan");
            }

          
            var result = mapper.Map<PlanDto>(plan);

            return Result<PlanDto>.ok(result);
        }

        public async Task<Result<IEnumerable<PlanDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetAllAsync(false , ct);
            if (!plan.Any())
            {
                return Result<IEnumerable<PlanDto>>.NotFound(default!,"Plan Is NotFound");
            }
            var mappedPlans = mapper.Map<IEnumerable<PlanDto>>(plan);
            return Result<IEnumerable<PlanDto>>.ok(mappedPlans);
          


        }

        public async Task<Result<PlanDto>> GetPlanById(int PlanId, CancellationToken ct = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(PlanId, ct);


            if (plan is null)
            {
                return Result<PlanDto>.NotFound(default!, "Plan is NotFound");
            }

            var mappedPlan = mapper.Map<PlanDto>(plan);

            return Result<PlanDto>.ok(mappedPlan);

        }

        public async Task<Result> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan is null)
            {
                return Result.NotFound("Plan is not found");
            }
            plan.IsActive = !plan.IsActive;
             unitOfWork.GetRepository<Plan>().UpDate(plan);
            var affectedRows = await unitOfWork.CompleteAysnc();

            return affectedRows > 0 ? Result.ok() : Result.Fail("Failed to update plan status");
        }

        public async Task<Result<PlanDto>> UpDatePlanAsync(int planId, UpDatePlanDto upDatePlanDto, CancellationToken ct = default)
        {
            var paln = await unitOfWork.GetRepository<Plan>().GetByIdAsync(planId , ct);
            if (paln is null)
            {
                return Result<PlanDto>.NotFound(default!, "Plan is NotFound");
            }

            if (string.IsNullOrWhiteSpace(upDatePlanDto.Name))
            {
                return Result<PlanDto>.Fail(default!, "Plan Name Is Required");
            }
            var repo = unitOfWork.GetRepository<Plan>();
            if (await repo.AnyAsync(p => p.Name == upDatePlanDto.Name && p.Id != planId))
            {
                return Result<PlanDto>.Fail(default!, "Plan Name Already Exists");
            }
            if (paln.Price <= 0)
            {
                return Result<PlanDto>.NotFound(default!, "Price must be greater than zero");
            }
            if (paln.DurationDays <= 0)
            {
                return Result<PlanDto>.NotFound(default!, "DurationDays Must Be More THan Zero");
            }

            mapper.Map(upDatePlanDto, paln);

           
            repo.UpDate(paln);

            var affectedRows = await unitOfWork.CompleteAysnc();

            if (affectedRows <= 0)
                return Result<PlanDto>.Fail(default!, "Failed to update plan");

            var result = mapper.Map<PlanDto>(paln);

            return Result<PlanDto>.ok(result);



        }
    }
}
