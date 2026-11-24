using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.IdentityDTO;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class LoginServices : ILoginServices
    {
        private readonly ILogger<ApplicationUser> logger;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IMapper mapper;

        public LoginServices( ILogger<ApplicationUser> logger , RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager , IMapper mapper)
        {
            this.logger = logger;
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.mapper = mapper;
        }
        public async Task<Result<bool>> CheckPassAsync(string Email, string Password, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(Email);
            if (user is null)
            {
                return Result<bool>.Fail(default!,$"User With{Email} is Not Found");
            }
            var isvalid = await userManager.CheckPasswordAsync(user, Password);
            return Result<bool>.ok(isvalid);
        }

        public async Task<Result<AdminDto>> CreateAdminAsync(CreateAdminDto createAdminDto, CancellationToken CT = default)
        {
            var admin = new ApplicationUser()
            {
                DisplayName = createAdminDto.DisplayName,
                Email = createAdminDto.Email,
                PhoneNumber = createAdminDto.PhoneNumber,
                UserName = createAdminDto.UserName,
            };

            var result = await userManager.CreateAsync(admin, createAdminDto.Password);


            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"{error.Code} : {error.Description}");
                }
                var errors = result.Errors.Select(e => new Result(false, e.Description, ResultKind.ValidationFailed)).ToList();
                return Result<AdminDto>.Fail(errors);
            }


            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ",
                    roleResult.Errors.Select(e => e.Description));

                logger.LogError("Failed to assign Admin role: {Errors}", errors);

                await userManager.DeleteAsync(admin);

                return Result<AdminDto>.Fail(default!, errors);
            }




            else
            {
                return Result<AdminDto>.ok(new AdminDto
                {
                    Id = admin.Id,
                    Email = admin.Email!,
                    UserName = admin.UserName!,
                    DisplayName = admin.DisplayName
                });

            }
              
        }

        public async Task<Result<AdminDto>> FindUserByEmailAsync(string Email, CancellationToken ct = default)
        {
            var Admin = await userManager.FindByEmailAsync(Email);
            if (Admin is null)
            {
                return Result<AdminDto>.Fail(default!,"User Is Not Found");
            }
            var roles = await userManager.GetRolesAsync(Admin);
            var adminDto = mapper.Map<AdminDto>(Admin);
            adminDto.Roles = roles;

            return Result<AdminDto>.ok(adminDto);
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRoles(string Email, CancellationToken ct = default)
        {
            var user = await userManager.FindByEmailAsync(Email);
            if (user is null)
            {
                return Result<IReadOnlyList<string>>.Fail(default!,"User Is Not Found");
            }
            var roles = await userManager.GetRolesAsync(user);
            return Result<IReadOnlyList<string>>.ok(roles.ToList());
        }

        public async Task<Result<bool>> SetPassAsync(AdminDto adminDto, string Userid, string newPassword, string CurrentPassword, CancellationToken ct = default)
        {
            var user = await userManager.FindByIdAsync(Userid);
            if (user is null)
            {
                return Result<bool>.Fail(default!, "");
            }
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                return Result<bool>.Fail(default!, "The Password is Not Correct");
            }
            if (string.IsNullOrWhiteSpace(CurrentPassword))
            {
                return Result<bool>.Fail(default!, "The CurrentPassword is Not Correct");

            }
            var result = await userManager.ChangePasswordAsync(user, CurrentPassword, newPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                return Result<bool>.Fail(default!,errors);
            }

            var updatedUser = mapper.Map<AdminDto>(user);

            return Result<bool>.ok(true);

        }

        public async Task<Result<AdminDto>> SetUserPhoneNumberAsync(string userid, string PhoneNumber, CancellationToken ct = default)
        {
            var user = await userManager.FindByIdAsync(userid);
            if (user is null)
            {
                return Result<AdminDto>.Fail(default!, "User Not Found");
            }
            else
            {
                var result = await userManager.SetPhoneNumberAsync(user, PhoneNumber);
                if (!result.Succeeded)
                {

                    return Result<AdminDto>.Fail(default!, "PhoneNumber is Not Updated");
                }
                var updatedUser = mapper.Map<AdminDto>(user);

                return Result<AdminDto>.ok(updatedUser);
            }
        }
    }
}
