using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.HealthProfileDTO;
using PowerFitess.BLL.Dtos.HealthRecordDTO;
using PowerFitess.BLL.Dtos.MembeDTO;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IMemberServices
    {
        Task<Result<IEnumerable<MemberDTO>>> GetAllAsync(CancellationToken ct = default);
        Task<Result<MemberDTO>> GetMemberByIdAsync(int Id, CancellationToken ct = default);
        Task<Result<HealthRecoedDTO>> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default);
        Task<Result<HealthProfileDTo>> GetMemberHealthProfile(int MemberId, CancellationToken ct = default);
        Task<Result<MemberDTO>> UpDateMemberAsync(int memberid, UpDateMemberDTO upDateMemberDTO, CancellationToken ct = default);

        Task<Result<MemberDTO>> CreateMemberAsync( CreateMemberDTO createMemberDTO , HealthProfileDTo healthProfileDTo, HealthRecoedDTO healthRecoedDTO, CancellationToken ct = default);


        Task<Result> DeleteMemberById(int id, CancellationToken ct = default); 

    }
}
