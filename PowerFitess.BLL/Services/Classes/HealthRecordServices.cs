using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Services.Interfaces;
using powerFitness.DAL.Entities;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class HealthRecordServices : IHealthRecordServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;

        public HealthRecordServices(IunitOfWork UnitOfWork , IMapper mapper)
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
        }
        public async Task<Result<HealthRecoedDTO>> CreateHealthRecord(int id , CreateHealthRecordDTO createHealthRecordDTO, CancellationToken ct = default)
        {
           var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(id,ct);
            if (member is null)
            {
                return Result<HealthRecoedDTO>.Fail(default!,"Not Found Any Membe!!");
            }

            if (createHealthRecordDTO.Height <= 0)
            {
                return Result<HealthRecoedDTO>.Fail(default!, "Height must be greater than zero");
            }

            if (createHealthRecordDTO.Weight <= 0)
            {
                return Result<HealthRecoedDTO>.Fail(default!, "Weight must be greater than zero");
            }

            if (createHealthRecordDTO.BodyFatPercentage < 0 || createHealthRecordDTO.BodyFatPercentage > 100)
            {
                return Result<HealthRecoedDTO>.Fail(default!, "Invalid Body Fat Percentage");
            }
            var healthRecord = mapper.Map<HealthRecord>(createHealthRecordDTO);
            healthRecord.memberId = member.Id;
            unitOfWork.GetRepository<HealthRecord>().Add(healthRecord);

            await unitOfWork.CompleteAysnc();
            var result = mapper.Map<HealthRecoedDTO>(healthRecord);

            return Result<HealthRecoedDTO>.ok(result);
        }

        public async Task<Result<HealthRecoedDTO>> GetHealthRecordByIdAsync(int recordid, CancellationToken ct = default)
        {
            var healthreco = await unitOfWork.GetRepository<HealthRecord>().GetByIdAsync(recordid);
            if (healthreco is null)
            {
                return Result<HealthRecoedDTO>.NotFound(default!, "No Found Any HealthRecord");
            }
            var result = mapper.Map<HealthRecoedDTO>(healthreco);
            await unitOfWork.CompleteAysnc();
            return Result<HealthRecoedDTO>.ok(result);
        }

        public async Task<Result<HealthRecoedDTO>> UpdateHealthRecord(UpDateHealthRecordDto upDateHealthRecordDto, int id, CancellationToken ct = default)
        {
            var healthRecordid = await unitOfWork.GetRepository<HealthRecord>().GetByIdAsync(id, ct);
            if (healthRecordid is null)
            {
                return Result<HealthRecoedDTO>.NotFound(default!,"NotFound Any HealthRecord ");
            }

            if (upDateHealthRecordDto.Height <= 0)
            {
                return Result<HealthRecoedDTO>.Fail(default!,"Height must be greater than zero");
            }

            if (upDateHealthRecordDto.Weight <= 0)
            {
                return Result<HealthRecoedDTO>.Fail(default!,"Weight must be greater than zero");
            }

            if (upDateHealthRecordDto.BodyFatPercentage < 0 || upDateHealthRecordDto.BodyFatPercentage > 100)
            {
                return Result<HealthRecoedDTO>.Fail(default!,"Invalid Body Fat Percentage");
            }
            mapper.Map(upDateHealthRecordDto, healthRecordid);

            unitOfWork.GetRepository<HealthRecord>().UpDate(healthRecordid);

            await unitOfWork.CompleteAysnc();

            var result = mapper.Map<HealthRecoedDTO>(healthRecordid);

            return Result<HealthRecoedDTO>.ok(result);
        }
    }
}
