
using Microsoft.AspNetCore.Identity;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.IdentityDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class AuthenticaServices : IAuthencServices
    {
        private readonly ILoginServices loginServices;
        private readonly ITokenServices tokenServices;

        public AuthenticaServices(ILoginServices loginServices , ITokenServices tokenServices)
        {
            this.loginServices = loginServices;
            this.tokenServices = tokenServices;
        }
        public async Task<Result<AdminDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var UserResult = await loginServices.FindUserByEmailAsync(loginDto.Email);
            // Get user email 
            if (!UserResult.Succes)
            {
                return Result<AdminDto>.Fail( default!,UserResult.Error);
            }
            // check pass
            var passcheck = await loginServices.CheckPassAsync(loginDto.Email, loginDto.Password, ct);
            if (!passcheck.Succes)
            {
                return Result<AdminDto>.Fail(default!, "Invalid Email Or Password");
            }
            if (!passcheck.Value)
            {
                return Result<AdminDto>.Fail(default!,"UnAuthorized");
            }

            var user = UserResult.Value;
            var rolesResult = await loginServices.GetUserRoles(user.Email);
            var roles = rolesResult.Value;
             var token = tokenServices.CreateToken(user.Id, user.Email, user.UserName, roles);
            return Result<AdminDto>.ok(new AdminDto()
            {
                Email = loginDto.Email,
                DisplayName = UserResult.Value.DisplayName,
                Token = token
            });

        }
    }
}
