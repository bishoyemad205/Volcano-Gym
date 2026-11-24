using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Dtos.TrainerDto;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly ITrainerRepo trainerRepo;

        public TrainerServices(IunitOfWork unitOfWork , IMapper mapper , ITrainerRepo trainerRepo)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.trainerRepo = trainerRepo;
        }
        public Task<Result<TrainerDto>> CreateTrainerAsync(CreateTrainerDto createTrainerDto, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<TrainerDto>> DeleteAsync(int Trainerid, CancellationToken ct = default)
        {
            var delete = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(Trainerid, ct);
            if (delete == null)
            {
                return Result<TrainerDto>.NotFound(default!, "Trainer Is NotFound");
            }
            var result = mapper.Map<TrainerDto>(delete);

            await unitOfWork.GetRepository<Trainer>().Delete(Trainerid);

            await unitOfWork.CompleteAysnc();

            return Result<TrainerDto>.ok(result);


        }

        public async Task<Result<IEnumerable<TrainerDto>>> FilterTrainer(TrainerFilterDto trainerFilterDto, CancellationToken ct = default)
        {
            var filter = await trainerRepo.FilterTrainerBySpeciality(trainerFilterDto.Specialties, ct);
            if (filter is null || filter.Any())
            {
                return Result<IEnumerable<TrainerDto>>.NotFound(default!, "Trainer Speciality NotFound");
            }
             var result = mapper.Map<IEnumerable<TrainerDto>>(filter);
            return Result<IEnumerable<TrainerDto>>.ok(result);

        }

        public async Task<Result<IEnumerable<TrainerDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var trainer = await trainerRepo.GetPageAsync(ct);
            if (trainer is null ||! trainer.Any())
            {
                return Result<IEnumerable<TrainerDto>>.NotFound(default!, "Trainer Is NotFound");
            }
            var result = mapper.Map<IEnumerable<TrainerDto>>(trainer);
            return Result<IEnumerable<TrainerDto>>.ok(result);
        }

        public async Task<Result<TrainerDto>> GetTrainerByIdAsync(int TrainerId, CancellationToken ct = default)
        {
           var trainer = await trainerRepo.GetDetailsAsync(TrainerId, ct);
            if (trainer is null)
            {
                return Result<TrainerDto>.NotFound(default!, "Trainer Is NotFound");
            }
            var result = mapper.Map<TrainerDto>(trainer);
            return Result<TrainerDto>.ok(result);

        }

        public async Task<Result<TrainerDto>> UpDateAsync(UpDateTrainerDto upDateTrainerDto, int trainerid, CancellationToken ct = default)
        {
            var repo = unitOfWork.GetRepository<Trainer>();

            
            var trainer = await repo.GetByIdAsync(trainerid, ct);

            if (trainer is null)
                return Result<TrainerDto>.NotFound(default!, "Trainer Not Found");

           
            if (await repo.AnyAsync(m => m.Email == upDateTrainerDto.Email && m.Id != trainerid))
            {
                return Result<TrainerDto>.Fail(default!, "Trainer's Email Already Exists");
            }

           
            if (await repo.AnyAsync(m => m.PhoneNumber == upDateTrainerDto.Phone && m.Id != trainerid))
            {
                return Result<TrainerDto>.Fail(default!, "Trainer's Phone Already Exists");
            }

           
            if (string.IsNullOrWhiteSpace(upDateTrainerDto.TrainerName))
            {
                upDateTrainerDto.TrainerName = upDateTrainerDto.Email.Split('@')[0];
            }

            
            mapper.Map(upDateTrainerDto, trainer);

            
            repo.UpDate(trainer);

            var result = await repo.CompleteAysnc();

            if (result <= 0)
                return Result<TrainerDto>.Fail(default!, "Failed To Update Trainer");

          
            var trainerDto = mapper.Map<TrainerDto>(trainer);

            return Result<TrainerDto>.ok(trainerDto);

        

        }   
     
    }
}
