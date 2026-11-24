using AutoMapper;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.BookingDTO;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Payment;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace PowerFitess.BLL.Services.Classes
{
    public class BookingServices : IBookingServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly PoweFitnesDbContext dbContext;

        private readonly IBookingRepo bookingRepo;
        private readonly IMapper mapper;
        private readonly IOptions<PricingSetting> pricing;

        public BookingServices(IunitOfWork UnitOfWork , PoweFitnesDbContext dbContext , IBookingRepo bookingRepo , IMapper mapper, IOptions<PricingSetting> pricing)
        {
            unitOfWork = UnitOfWork;
            this.dbContext = dbContext;
            this.bookingRepo = bookingRepo;
            this.mapper = mapper;
            this.pricing = pricing;
        }

        public async Task<Result> CancelBookingAsync(int BookingId, CancellationToken ct = default)
        {
           var cancebook = await unitOfWork.GetRepository<Booking>().GetByIdAsync(BookingId, ct);
            if (cancebook is null)
            {
                return Result.NotFound("No Booking Found");
            }
            if (cancebook.Status == BookingStatus.Cancelled)
            {
                return Result.Fail("Booking is already cancelled");
            }

            cancebook.Status = BookingStatus.Cancelled;
            cancebook.CancelledAt = DateTime.UtcNow;

            unitOfWork.GetRepository<Booking>().UpDate(cancebook);

            await unitOfWork.CompleteAysnc();

            return Result.ok();
        }

        public async Task<Result<BookingDto>> CreatePrivateBookingAsync(CreatePrivateBookDto createPrivateBookDto, CancellationToken ct = default)
        {

            
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(createPrivateBookDto.MemberId);
            if (member is null)
            {
                return Result<BookingDto>.NotFound(default!, "Member Is Not Found");
            }

            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(createPrivateBookDto.TrainerId);
            if (trainer is null)
            {
                return Result<BookingDto>.NotFound(default!, "Trainer Is Not Found");
            }
        

            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(createPrivateBookDto.Categoryid);
            if (category is null)
            {
                return Result<BookingDto>.NotFound(default!, "category Is Not Found");
            }

            var trainerAvailabilty = await bookingRepo.GetTrainerAvailabilty(createPrivateBookDto.TrainerId , ct);

            if (trainerAvailabilty is null)
            {
                return Result<BookingDto>.NotFound(default!, "Trainer Not Found");
            }

            if (trainerAvailabilty.TrainerAvailability is null)
            {
                return Result<BookingDto>.Fail( default!,"Trainer has no availability");

            }

            var requestDay = createPrivateBookDto.StartDate.DayOfWeek;
            var requestTime = createPrivateBookDto.StartTime;
            var isAvailable =
                trainerAvailabilty.TrainerAvailability.DayOfWeek == requestDay &&
               trainerAvailabilty.TrainerAvailability.FromTime <= requestTime &&
               requestTime < trainerAvailabilty.TrainerAvailability.ToTime;

            if (!isAvailable)
            {
                return Result<BookingDto>.Fail(
                    default!, "Trainer is not available at this time");
            }
            var startDate = createPrivateBookDto.StartDate.Date.Add(createPrivateBookDto.StartTime.ToTimeSpan());


            var endDate = startDate.AddMinutes(60);

            var hasConflict = await bookingRepo.HasTrainerConfilctAsync(trainer.Id, startDate, endDate, ct);

            if (hasConflict)
            {
                return Result<BookingDto>.Fail(default!, "Trainer already has a session at this time");

            }
            var session = new Session
            {
                StartDate = startDate,
                EndDate = endDate,
                TrainerId = trainer.Id,
                CategoryId = category.Id,
                SessionType = SessionType.Private,
                Capacity = 1,
                Duration = Duration.Minutes60,
                Name = "Private Training",
                Title = "Private Training",
                Description = "One-to-one personal training"

            };
             
            var Booking = new Booking
            {
                MemberId = member.Id,
                Session = session,
                Status = BookingStatus.Confirmed,
                BookedBy = "...",
       
            };

            var Payment = new PowerFitness.DAL.Entities.Payment
            {
                Booking = Booking,
                PaymentType = PaymentType.PrivateSession,
                PaymentMethod = createPrivateBookDto.PaymentMethod,
                PaymentStatus = createPrivateBookDto.PaymentStatus,
                Amount = pricing.Value.PrivateSessionPrice,
                PaymentDate = DateTime.UtcNow,


            };
            unitOfWork.GetRepository<Session>().Add(session);

            unitOfWork.GetRepository<Booking>().Add(Booking);

            unitOfWork.GetRepository< PowerFitness.DAL.Entities.Payment >().Add(Payment);

            await unitOfWork.CompleteAysnc();

            var bookingDto = mapper.Map<BookingDto>(Booking);

            return Result<BookingDto>.ok(default!);






        }

        public async Task<Result<BookingDto>> CreatePublicBookingAsync(CreatePublicBookDto createPublicBookDto, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(createPublicBookDto.MemberId, ct);
            if(member is null )
                return Result<BookingDto>.Fail(default!,"The Member Is NotFound");

            var Trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(createPublicBookDto.TrainerId);
            if (Trainer is null)
                return Result<BookingDto>.Fail(default!, "The Trainer Is NotFound");

            var Category = await  unitOfWork.GetRepository<Category>().GetByIdAsync(createPublicBookDto.Categoryid);
                if (Category is null)
                return Result<BookingDto>.Fail(default!,"The Category is NotFound ");

            var trainerAvailabilty = await bookingRepo.GetTrainerAvailabilty(createPublicBookDto.TrainerId, ct);
            if (trainerAvailabilty is null || trainerAvailabilty.TrainerAvailability is null)
                return Result<BookingDto>.Fail(default!,"The Trainer is NotFount Or Not Availabilty ");
            var requestDay = createPublicBookDto.StartDate.DayOfWeek;
            var requestTime = createPublicBookDto.StartTime;
            var isAvailable =
                trainerAvailabilty.TrainerAvailability.DayOfWeek == requestDay &&
               trainerAvailabilty.TrainerAvailability.FromTime <= requestTime &&
               requestTime < trainerAvailabilty.TrainerAvailability.ToTime;

            if (!isAvailable)
            {
                return Result<BookingDto>.Fail(
                    default!, "Trainer is not available at this time");
            }
            var startDate = createPublicBookDto.StartDate.Date.Add(createPublicBookDto.StartTime.ToTimeSpan());


            var endDate = startDate.AddMinutes(60);

            var hasConflict = await bookingRepo.HasTrainerConfilctAsync(Trainer.Id, startDate, endDate, ct);

            if (hasConflict)
            {
                return Result<BookingDto>.Fail(default!, "Trainer already has a session at this time");

            }
            var session = new Session
            {
                StartDate = startDate,
                EndDate = endDate,
                TrainerId = Trainer.Id,
                CategoryId = Category.Id,
                SessionType = SessionType.Private,
                Capacity = 1,
                Duration = Duration.Minutes60,
                Name = "Public Training",
                Title = "Public Training",
                Description = "Group mobility training session"

            };
            var Booking = new Booking
            {
                MemberId = member.Id,
                Session = session,
                Status = BookingStatus.Confirmed,
                BookedBy = "...",

            };

            unitOfWork.GetRepository<Session>().Add(session);

            unitOfWork.GetRepository<Booking>().Add(Booking);

            await unitOfWork.CompleteAysnc();

            var bookingDto = mapper.Map<BookingDto>(Booking);

            return Result<BookingDto>.ok(default!);
        }

        public async Task<Result<IEnumerable<BookingDto>>> GetAllBookingAsync(CancellationToken ct = default)
        {
            var booking = await bookingRepo.GetPageDataAsync(ct);
            if (!booking.Any())
            {
                return Result<IEnumerable<BookingDto>>.NotFound(Enumerable.Empty<BookingDto>(), "No Booking Found");
            }

            var result = mapper.Map<IEnumerable<BookingDto>>(booking);

            return Result<IEnumerable<BookingDto>>.ok(result);
        }

        public async Task<Result<BookingDto>> GetBookingByIdAsync(int BookingId, CancellationToken ct = default)
        {
            var book = await bookingRepo.GetDetailsAsync(BookingId, ct);
            if (book is null)
            {
                return Result<BookingDto>.NotFound(default!, "Booking is NotFound");
            }
            var result = mapper.Map<BookingDto>(book);

            return Result<BookingDto>.ok(result);
        }
    }
}
