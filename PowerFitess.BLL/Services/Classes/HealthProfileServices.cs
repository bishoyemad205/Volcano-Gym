using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class HealthProfileServices : IhealthProfileServicescs
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public HealthProfileServices(IunitOfWork UnitOfWork , IMapper mapper)
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
        }
        public async Task<Result<HealthProfileDTo>> CreateHealthProfileAsync(int id ,CreateHealthProfileDTO createHealthProfileDTO, CancellationToken ct = default)
        {
            var membermethod = await unitOfWork.GetRepository<Member>().GetByIdAsync(id);
            if (membermethod is null)
            {
                return Result<HealthProfileDTo>.NotFound(default!, "Member Not Found!");
            }

            var healthprof = await unitOfWork.GetRepository<HealthProfile>().GetAllAsync(false,ct);
            if (healthprof.Any(i => i.Memberid== membermethod.Id))
            {
                return Result<HealthProfileDTo>.Fail(default!,"Member already has a Health Profile!");
            }
           
            var mapperHealh = mapper.Map<HealthProfile>(createHealthProfileDTO);
            mapperHealh.Memberid = membermethod.Id;
            unitOfWork.GetRepository<HealthProfile>().Add(mapperHealh);

            await unitOfWork.CompleteAysnc();
            var result = mapper.Map<HealthProfileDTo>(mapperHealh);
            return Result<HealthProfileDTo>.ok(result);
        }

        public async Task<Result<HealthProfileDTo>> UpDateHealthProfile(UpdateHealthProfileDTO updateHealthProfileDTO, int id, CancellationToken ct = default)
        {
            var healthprof = await unitOfWork.GetRepository<HealthProfile>().GetByIdAsync(id,ct);
            if (healthprof is null)
            {
                return Result<HealthProfileDTo>.NotFound(default!, "No HealthProfille Found!!");
            }
            mapper.Map(updateHealthProfileDTO, healthprof);

            unitOfWork.GetRepository<HealthProfile>().UpDate(healthprof);

            await unitOfWork.CompleteAysnc();

            var result = mapper.Map<HealthProfileDTo>(healthprof);

            return Result<HealthProfileDTo>.ok(result);

        }
    }
}
