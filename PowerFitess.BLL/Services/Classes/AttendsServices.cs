using AutoMapper;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.AttendsDTO;
using PowerFitess.BLL.Dtos.BookingDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Enums;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class AttendsServices : IAttendsServices
    {
        private readonly IunitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IAttendRepo attendRepo;

        public AttendsServices(IunitOfWork UnitOfWork , IMapper mapper , IAttendRepo attendRepo)
        {
            unitOfWork = UnitOfWork;
            this.mapper = mapper;
            this.attendRepo = attendRepo;
        }
        public async Task<Result<IEnumerable<AttendsDto>>> FilterAttendByBook(AttendFilterDto attendFilterDto, CancellationToken ct = default)
        {
            var booking = await attendRepo.FilterAttendByBookAsync(attendFilterDto.Date ,attendFilterDto.Status , attendFilterDto.MemberName, ct);
            if (booking is null || !booking.Any())
            {
                return Result<IEnumerable<AttendsDto>>.NotFound(Enumerable.Empty<AttendsDto>(), "No Attendance Found");
            }
            var result = mapper.Map<IEnumerable<AttendsDto>>(booking);

            return Result<IEnumerable<AttendsDto>>.ok(result);
        }

        public async Task<Result<IEnumerable<AttendsDto>>> GetAllAsync(CancellationToken ct = default)
        {
            var attend = await attendRepo.GetPageDataAsync(ct);
            if (attend is null || !attend.Any())
            {
                return Result<IEnumerable<AttendsDto>>.NotFound(default!, "No Found Any Attend");
            }
            var result = mapper.Map<IEnumerable<AttendsDto>>(attend);

            return Result<IEnumerable<AttendsDto>>.ok(result);
        }

        public async Task<Result<IEnumerable<AttendsDto>>> GetAttendanceByDateAsync(DateOnly date, CancellationToken ct = default)
        {
            var attends = await attendRepo.GetAttendanceByDateAsync(date , ct);
            if (!attends.Any())
            {
                return Result<IEnumerable<AttendsDto>>.NotFound(Enumerable.Empty<AttendsDto>(), "No Attendance Found");
            }
            var result = mapper.Map<IEnumerable<AttendsDto>>(attends);

            return Result<IEnumerable<AttendsDto>>.ok(result);

        }

        public async Task<Result<AttendsDto>> GetAttendsByIdAsync(int AttendId, CancellationToken ct = default)
        {
            var attendss = await attendRepo.GetDetailsAsync(AttendId, ct);
            if (attendss is null)
            {
                return Result<AttendsDto>.NotFound(default!," Not Found Any Attend ");
            }
            var result = mapper.Map<AttendsDto>(attendss);
            return Result<AttendsDto>.ok(result);
        }

        public async Task<Result<AttendsDto>> MarkAttendesAsync(int BookingId, CancellationToken ct = default)
        {
            var check = await unitOfWork.GetRepository<Booking>().GetByIdAsync(BookingId, ct);
            if(check is null)
            {
                return Result<AttendsDto>.NotFound(default!, "Booking is notFound");
                 
            }
            var attend = new Attend()
            { 
              BookingId = BookingId,
                Status = AttendsStatus.Present,
                CheckinTime = DateTime.Now

            };
              unitOfWork.GetRepository<Attend>().Add(attend);

            await unitOfWork.CompleteAysnc();

            var result = mapper.Map<AttendsDto>(attend);

            return Result<AttendsDto>.ok(result);

        }

        public async Task<Result<AttendsDto>> UpDateAttendAsync(UpdateAttendDto updateAttendDto,int Attendid, CancellationToken ct = default)
        {
            var updateAttend = await unitOfWork.GetRepository<Attend>().GetByIdAsync(Attendid, ct);
            if (updateAttend is null)
            {
                return Result<AttendsDto>.NotFound(default!, "Not Found Any Attendes");
            }
            updateAttend.Status = updateAttendDto.Status;
            updateAttend.Note = updateAttendDto.Note;

            if (updateAttendDto.Status == AttendsStatus.Present || updateAttendDto.Status == AttendsStatus.Late)
            {
                updateAttend.CheckinTime = DateTime.Now;
            }
            else
            {
                updateAttend.CheckinTime = null;
            }

            unitOfWork.GetRepository<Attend>().UpDate(updateAttend);

            await unitOfWork.CompleteAysnc();

            var attendDto = mapper.Map<AttendsDto>(updateAttend);

            return Result<AttendsDto>.ok(attendDto);


        }

      
    }
}
