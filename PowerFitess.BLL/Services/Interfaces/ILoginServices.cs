using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.IdentityDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Interfaces
{
    public interface ILoginServices
    {
        Task<Result<AdminDto>> FindUserByEmailAsync(String Email, CancellationToken ct = default);
        Task<Result<bool>> CheckPassAsync(string Email, string Password, CancellationToken ct = default);
        Task<Result<AdminDto>> CreateAdminAsync( CreateAdminDto createAdminDto, CancellationToken CT = default);
        Task<Result<IReadOnlyList<string>>> GetUserRoles(string Email, CancellationToken ct = default);
        Task<Result<bool>> SetPassAsync(AdminDto adminDto, string Userid, string newPassword, string CurrentPassword, CancellationToken ct = default);
        Task<Result<AdminDto>> SetUserPhoneNumberAsync(string userid, string PhoneNumber, CancellationToken ct = default);
    }
}
