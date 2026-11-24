using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitess.BLL.Services.Interfaces;
using powerFitness.DAL.Entities;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PowerFitess.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepo memberRepo;
        private readonly IMapper mapper;
        private readonly IunitOfWork unitOfWork;

        public MemberServices( IMemberRepo memberRepo,IMapper mapper, IunitOfWork UnitOfWork )
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
           
            unitOfWork = UnitOfWork;
        }

        public async Task<Result<MemberDTO>> CreateMemberAsync(CreateMemberDTO createMemberDTO,HealthProfileDTo healthProfileDTo , HealthRecoedDTO healthRecoedDTO , CancellationToken ct = default)
        {
            var EmailExist = await unitOfWork.GetRepository<Member>().AnyAsync(e => e.Email == createMemberDTO.Email , ct);
            var phoneExist = await unitOfWork.GetRepository<Member>().AnyAsync(e => e.PhoneNumber == createMemberDTO.PhoneNumber, ct);
            if (EmailExist)
                return Result<MemberDTO>.Fail(default!, "Email Already Exists");

            if (phoneExist)
                return Result<MemberDTO>.Fail(default!, "Phone Number Already Exists");
            var member = mapper.Map<Member>(createMemberDTO);
            var healthRecord = mapper.Map<HealthRecord>(healthRecoedDTO); 
            var healthProfile = mapper.Map<HealthProfileServices>(healthProfileDTo); 
            var newPhoto = member.Photo; ///////////////////////////////MemberPhoto "Achamentservices"
            await unitOfWork.GetRepository<Member>().CompleteAysnc();

            var memberDTO = mapper.Map<MemberDTO>(member);

            return Result<MemberDTO>.ok(memberDTO);

        }

        public async Task<Result> DeleteMemberById(int id, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member is null)
            {
                return Result.Fail("The Member IsNotFound");
            }

            var HasFutureBookings = await unitOfWork.GetRepository<Booking>().AnyAsync(m => m.Id == id && m.Session.EndDate > DateTime.Now);
            if (HasFutureBookings) return Result.Fail("Can't Delete Member Cause He Has A Future Booking");
            unitOfWork.GetRepository<Member>().Delete(id);

            //if (member.Photo is not null)
            //{
            //    attachmentServices.Delete(member.Photo, "MemberPicture");
            //}

            var result = await unitOfWork.CompleteAysnc();

            return result > 0 ? Result.ok() : Result.Fail("Failed To Delete Member");
        }

        public async Task<Result<IEnumerable<MemberDTO>>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetPageDataAsync(ct);

            if (!members.Any())
            {
                return Result<IEnumerable<MemberDTO>>.NotFound(Enumerable.Empty<MemberDTO>(), "No Members Found");
            }

            var result = mapper.Map<IEnumerable<MemberDTO>>(members);

            return Result<IEnumerable<MemberDTO>>.ok(result);

        }

        public async Task<Result<MemberDTO>> GetMemberByIdAsync(int Id, CancellationToken ct = default)
        {
           var Member = await memberRepo.GetDetailsAsync(Id,ct);
            if (Member is null)
            {
                return Result<MemberDTO>.NotFound(default!, "This Member Is Not Found");
            }
            var result = mapper.Map<MemberDTO>(Member);

            return Result<MemberDTO>.ok(result);
        }

        public async Task<Result<HealthProfileDTo>>GetMemberHealthProfile(int MemberId, CancellationToken ct = default)
        {
            var healthProfile = await memberRepo.FirstOrDefault(M => M.Id == MemberId, false, ct);
            if (healthProfile is null)
                return Result<HealthProfileDTo>.NotFound(default!, "Health profile not found");
            else
            {

                var result = mapper.Map<HealthProfileDTo>(healthProfile);

                return Result<HealthProfileDTo>.ok(result);
            }

        }

        public async Task<Result<HealthRecoedDTO>> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default)
        {
            var HealthRecord = await memberRepo.FirstOrDefault(M => M.Id == MemberId, false, ct);
            if (HealthRecord is null)
                return Result<HealthRecoedDTO>.NotFound(default!, "Health profile not found");
            else
            {

                var result = mapper.Map<HealthRecoedDTO>(HealthRecord);

                return Result<HealthRecoedDTO>.ok(result);
            }
        }

        public async Task<Result<MemberDTO>> UpDateMemberAsync(int memberid, UpDateMemberDTO upDateMemberDTO, CancellationToken ct = default)
        {
            var memberRepo = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberid, ct);
            if (memberRepo is null)
            { 
                return Result<MemberDTO>.NotFound(default!,"The Member Is NotFound");
            }
            if (await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == upDateMemberDTO.Email && m.Id != memberRepo.Id)) return Result<MemberDTO>.Fail(default!, "Membr's Email Already Exists");
            if (await unitOfWork.GetRepository<Member>().AnyAsync(m => m.PhoneNumber == upDateMemberDTO.Phone && m.Id != memberRepo.Id)) return Result<MemberDTO>.Fail(default!,"Membr's Phone Already Exists");
            {
                upDateMemberDTO.Name = !string.IsNullOrEmpty(memberRepo.Name)
                    ? upDateMemberDTO.Name
                    : upDateMemberDTO.Email.Split('@')[0];
            }
            var memberModel = mapper.Map(upDateMemberDTO, memberRepo);
            unitOfWork.GetRepository<Member>().UpDate(memberModel);

            unitOfWork.GetRepository<Member>().UpDate(memberModel);
            var result = await unitOfWork.GetRepository<Member>().CompleteAysnc();
            return result > 0 ? Result<MemberDTO>.ok(default!) : Result<MemberDTO>.Fail(default!,"Failed To UpDate Member");
          

        }


    }
}
