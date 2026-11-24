using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.MemberShipDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class MemberShipServices : IMemberShipServices
    {
        private readonly PoweFitnesDbContext dbContext;
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IMemberShipRepo memberShipRepo;

        public MemberShipServices(PoweFitnesDbContext dbContext , IunitOfWork UnitOfWork , IMemberShipRepo memberShipRepo, IMapper mapper)
        {
            this.dbContext = dbContext;
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
            this.memberShipRepo = memberShipRepo; 
        }

        public async Task<Result<MemberShipDto>> CreateMemberShipAsync(CreateMemberShipDTO createMemberShipDTO, CancellationToken ct = default)
        {
            // Check Plan
            var plan = await unitOfWork.GetRepository<Plan>()
                .GetByIdAsync(createMemberShipDTO.PlanId, ct);

            if (plan is null)
                return Result<MemberShipDto>.NotFound(default!, "Plan Not Found");

            if (!plan.IsActive)
                return Result<MemberShipDto>.Fail(default!, "This Plan Is Not Active");

            // Check Member
            var member = await unitOfWork.GetRepository<Member>().FirstOrDefault(m => m.Id == createMemberShipDTO.MemberId, false, ct);


            if (member is null)
                return Result<MemberShipDto>.NotFound(default!, "Member Not Found");

            // Validate StartDate
            if (createMemberShipDTO.StartDate.Date < DateTime.Today)
                return Result<MemberShipDto>.Fail(default!, "Invalid Start Date");

            // Check Existing Membership
            var existingMembership = await unitOfWork.GetRepository<Membership>().FirstOrDefault(m => m.MemberId == createMemberShipDTO.MemberId && m.EndDate > DateTime.Now, false, ct);

            if (existingMembership is not null)
                return Result<MemberShipDto>.Fail(default!, "Member Already Has An Active Membership");



            // Validate Duration
            if (plan.DurationDays <= 0)
                return Result<MemberShipDto>.Fail(default!, "Invalid Plan Duration");

            // Calculate EndDate
            var endDate = createMemberShipDTO.StartDate.AddDays(plan.DurationDays);

            // Mapping
            var membership = mapper.Map<Membership>(createMemberShipDTO);

            membership.EndDate = endDate;

            // Add
            unitOfWork.GetRepository<Membership>().Add(membership);

            // Save
            await unitOfWork.CompleteAysnc();

            // Return DTO
            var membershipDto = mapper.Map<MemberShipDto>(membership);

            return Result<MemberShipDto>.ok(membershipDto);
        }



      






        public async Task<Result> DeleteAsync(int MemberShipId, CancellationToken ct = default)
        {
 
            var membership = await unitOfWork.GetRepository<Membership>()
                .GetByIdAsync(MemberShipId, ct);

            if (membership is null)
                return Result.NotFound("Membership Not Found");

            if (membership.IsCancelled)
                return Result.Fail("Membership Already Cancelled");

            membership.IsCancelled = true;
            membership.CancelledAt = DateTime.Now;

            unitOfWork.GetRepository<Membership>().UpDate(membership);

            await unitOfWork.CompleteAysnc();

            return Result.ok();
        }
        

        public async Task<Result<IEnumerable<MemberShipDto>>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var member = await memberShipRepo.GetPageDataAsync(ct);
            if (!member.Any())
            {
                return Result<IEnumerable<MemberShipDto>>.Fail(Enumerable.Empty<MemberShipDto>(), "No Memberships Found");
            }
            var result = mapper.Map<IEnumerable<MemberShipDto>>(member);

            return Result<IEnumerable<MemberShipDto>>.ok(result);
        }

        public async Task<Result<MemberShipDto>> GetByIdAsync(int MemberShipById, CancellationToken ct = default)
        {
            var member = await memberShipRepo.GetDetailsAsync(MemberShipById, ct);
            if (member is null)
            {
                return Result<MemberShipDto>.NotFound(default!,"No MemberShipFound");
            }
            var result = mapper.Map<MemberShipDto>(member);
            return Result<MemberShipDto>.ok(result);

        }

        public async Task<Result<MemberShipDto>> ReNewMemberShipAsync(int MemberShipId, RenewMemberShipDto renewMemberShipDto, CancellationToken ct = default)
        {
    
            // 1. Check Membership
            var membership = await unitOfWork.GetRepository<Membership>()
                .GetByIdAsync(MemberShipId, ct);

            if (membership is null)
                return Result<MemberShipDto>.NotFound(default!, "Membership Not Found");

            // 2. Check Cancellation
            if (membership.IsCancelled)
                return Result<MemberShipDto>.Fail(default!, "Membership Is Cancelled");

            // 3. Get Plan
            var plan = await unitOfWork.GetRepository<Plan>()
                .GetByIdAsync(membership.PlanId, ct);

            if (plan is null)
                return Result<MemberShipDto>.NotFound(default!, "Plan Not Found");

            // 4. Check Plan Active
            if (!plan.IsActive)
                return Result<MemberShipDto>.Fail(default!, "This Plan Is Not Active");

            // 5. Validate Duration
            if (plan.DurationDays <= 0)
                return Result<MemberShipDto>.Fail(default!, "Invalid Plan Duration");

            // 6. Calculate New StartDate
            var startDate = membership.EndDate > DateTime.Now
                ? membership.EndDate
                : DateTime.Now;

            // 7. Calculate New EndDate
            var endDate = startDate.AddDays(plan.DurationDays);

            // 8. Update Membership
            membership.StartDate = startDate;
            membership.EndDate = endDate;

            // 9. Save Changes
            await unitOfWork.CompleteAysnc();

            // 10. Mapping
            var membershipDto = mapper.Map<MemberShipDto>(membership);

            return Result<MemberShipDto>.ok(membershipDto);
        }
    }

        //public Task<Result<MemberShipDto>> UpDateMemberShipDto(int MemberShipId, UpDateMemberShipDto upDateMemberShipDto, CancellationToken ct = default)
        //{
        //    throw new NotImplementedException();
        //}
}

