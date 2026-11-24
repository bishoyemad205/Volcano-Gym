using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.BookingDTO;
using PowerFitess.BLL.Dtos.SessionDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class SessionServices : ISessionServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly ISessionRepo sessionRepo;

        public SessionServices(IunitOfWork UnitOfWork , IMapper mapper , ISessionRepo sessionRepo )
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
            this.sessionRepo = sessionRepo;
        }
        public async Task<Result<SessionDto>> CreateSessionAsnc(CreateSessionDto createSessionDto, CancellationToken ct = default)
        {
            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(createSessionDto.TrainerId, ct);
            if (trainer is null)
            {
                return Result<SessionDto>.NotFound(default!, "Trainer Is Not Found");
            }

            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(createSessionDto.CategoryId , ct);
            if (category is null)
            {
                return Result<SessionDto>.NotFound(default!, "Catgory is Not Found");
            }

            if (createSessionDto.StartDate <= DateTime.Now)
            {
                return Result<SessionDto>.Fail(default!, "Invalid Session Date");
            }

            if (createSessionDto.Capacity <= 0)
            {
                return Result<SessionDto>.Fail(default!, "Invalid Capacity");
            }

            var trainerAvailabilty = await sessionRepo.GetTrainerAvailabilty(createSessionDto.TrainerId, ct);
            if (trainerAvailabilty is null)
            {
                return Result<SessionDto>.NotFound(default!, "Trainer is Not Found");
            }
            var RequestDay = createSessionDto.StartDate.DayOfWeek;
            var RequestTime = createSessionDto.StartTime;
            var isAvailable = trainerAvailabilty.TrainerAvailability.DayOfWeek == RequestDay &&
                trainerAvailabilty.TrainerAvailability.FromTime == RequestTime
                && RequestTime < trainerAvailabilty.TrainerAvailability.ToTime;

            if (!isAvailable)
            {
                return Result<SessionDto>.Fail(default!, "Trainer is not available at this time");
            }
            var startDate = createSessionDto.StartDate.Date.Add(createSessionDto.StartTime.ToTimeSpan());

            var hasConflict = await sessionRepo.HasTrainerConfilctAsync(trainer.Id, startDate, createSessionDto.EndDate, ct);

            if (hasConflict)
            {
                return Result<SessionDto>.Fail(default!, "Trainer already has a session at this time");

            }

            var session = new Session
            {
                TrainerId = trainer.Id,
                CategoryId = category.Id,

                StartDate = createSessionDto.StartDate,
                EndDate = createSessionDto.StartDate.AddMinutes(60),

                Name = createSessionDto.Name,
                Title = createSessionDto.Title,
                Description = createSessionDto.Description,

                Capacity = createSessionDto.Capacity,
                Duration = createSessionDto.Duration,
                SessionType = createSessionDto.SessionType
            };

            unitOfWork.GetRepository<Session>().Add(session);

            await unitOfWork.CompleteAysnc();

            var sessionDto = mapper.Map<SessionDto>(session);

            return Result<SessionDto>.ok(sessionDto);

        }

        public async Task<Result> DeleteAsync(int sessionId, CancellationToken ct = default)
        {
            var DeleteSession = await unitOfWork.GetRepository<Session>().GetByIdAsync(sessionId);
            if (DeleteSession is null)
            {
                return Result.NotFound("Session is Not Found");
            }
           unitOfWork.GetRepository<Session>().Delete(sessionId);

            await unitOfWork.CompleteAysnc();

            return Result.ok();
        }

        public async Task<Result<IEnumerable<SessionDto>>> GetAllSessionAsync(CancellationToken ct = default)
        {
           var session = await sessionRepo.GetPageDataAsync(ct);
            if (session.Any())
            {
                return Result<IEnumerable<SessionDto>>.NotFound(default!, "Session is Not Found");
            }
            var result = mapper.Map<IEnumerable<SessionDto>>(session);

            return Result<IEnumerable<SessionDto>>.ok(result);
        }

        public async Task<Result<SessionDto>> GetSessionById(int sessionId, CancellationToken ct = default)
        {
           var session = await sessionRepo.GetDetailsAsync(sessionId,ct);
            if (session is null)
                return Result<SessionDto>.NotFound( default!,"Session is Not Found");
            var result = mapper.Map<SessionDto>(session);

            return Result<SessionDto>.ok(result);

        }

        public async Task<Result<SessionDto>> UpDateSessionAsync(UpDateSessionDto upDateSessionDto, int sessionId, CancellationToken ct = default)
        {
      
            var session = await unitOfWork.GetRepository<Session>()
                .GetByIdAsync(sessionId, ct);

            if (session is null)
                return Result<SessionDto>.NotFound(default!, "Session Not Found");


     
            var trainer = await unitOfWork.GetRepository<Trainer>()
                .GetByIdAsync(upDateSessionDto.TrainerId, ct);

            if (trainer is null)
                return Result<SessionDto>.NotFound(default!, "Trainer Not Found");


       
            var category = await unitOfWork.GetRepository<Category>()
                .GetByIdAsync(upDateSessionDto.CategoryId, ct);

            if (category is null)
                return Result<SessionDto>.NotFound(default!, "Category Not Found");


          
            var startDate = upDateSessionDto.StartDate;
            var endDate = startDate.AddMinutes(60);


      
            var hasConflict = await sessionRepo.HasTrainerConfilctAsync(
                trainer.Id, startDate, endDate, ct);

            if (hasConflict)
                return Result<SessionDto>.Fail(default!, "Trainer has another session at this time");


        
            session.TrainerId = trainer.Id;
            session.CategoryId = category.Id;
            session.StartDate = startDate;
            session.EndDate = endDate;
            session.Name = upDateSessionDto.Name;
            session.Title = upDateSessionDto.Title;
            session.Description = upDateSessionDto.Description;
            session.Capacity = upDateSessionDto.Capacity;
            session.Duration = upDateSessionDto.Duration;
            session.SessionType = upDateSessionDto.SessionType;


 
            unitOfWork.GetRepository<Session>().UpDate(session);

            await unitOfWork.CompleteAysnc();


       
            var sessionDto = mapper.Map<SessionDto>(session);

            return Result<SessionDto>.ok(sessionDto);
        }
    }
}
