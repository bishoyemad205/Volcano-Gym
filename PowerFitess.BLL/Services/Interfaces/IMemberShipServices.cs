using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.MemberShipDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface IMemberShipServices
    {
        Task<Result<IEnumerable<MemberShipDto>>> GetAllMemberShipAsync(CancellationToken ct = default);
        Task<Result<MemberShipDto>> GetByIdAsync(int MemberShipById, CancellationToken ct = default);
        Task<Result<MemberShipDto>> CreateMemberShipAsync(CreateMemberShipDTO createMemberShipDTO , CancellationToken ct = default);
        //Task<Result<MemberShipDto>> UpDateMemberShipDto(int MemberShipId,UpDateMemberShipDto upDateMemberShipDto, CancellationToken ct = default);
        Task<Result<MemberShipDto>> ReNewMemberShipAsync(int MemberShipId, RenewMemberShipDto renewMemberShipDto, CancellationToken ct = default);
        Task<Result> DeleteAsync(int MemberShipId , CancellationToken ct = default);

    }
}
