using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Dtos.EmpolyeeDTo;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class EmpolyeeServices : IEmployeeServices
    {
        private readonly UserManager<ApplicationUser> userManager;

        public EmpolyeeServices(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }
        public async Task<Result<EmployeeDTO>> CreateAsync(CreateEmployeeDTO dto)
        {
            var user = new ApplicationUser
            {
                DisplayName = dto.DisplayName,
                UserName = dto.UserName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber
            };
            var res = await userManager.CreateAsync(user, dto.Password);   
            if (!res.Succeeded) return Result<EmployeeDTO>.Fail(default!, ""); 
            await userManager.AddToRolesAsync(user, dto.Roles);
            return Result<EmployeeDTO>.ok(new EmployeeDTO(user.Id, user.DisplayName, user.UserName, user.Email, user.PhoneNumber, dto.Roles));
        }
        

        public async Task<Result<bool>> DeleteAsync(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user is null)
                return Result<bool>.NotFound(false, "User not found");

            var result = await userManager.DeleteAsync(user);

            if (!result.Succeeded)
                return Result<bool>.Fail(
                    false,
                    string.Join(", ", result.Errors.Select(e => e.Description))
                );

            return Result<bool>.ok(true);

        }

        public async Task<Result<IEnumerable<EmployeeDTO>>> GetAllAsync()
        {
            var users = await userManager.Users.AsNoTracking().ToListAsync();
            var list = new List<EmployeeDTO>();
            foreach (var u in users)
            {
                var roles = await userManager.GetRolesAsync(u);
                list.Add(new EmployeeDTO(u.Id, u.DisplayName, u.UserName!, u.Email!, u.PhoneNumber, roles));
            }
            return Result<IEnumerable<EmployeeDTO>>.ok(list);
        }

        public async Task<Result<EmployeeDTO>> UpdateAsync(string id, UpdateEmployeeDTO dto)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user is null)
                return Result<EmployeeDTO>.NotFound(default!, "Employee not found");

            // 1) البيانات الأساسية
            user.DisplayName = dto.DisplayName;
            user.Email = dto.Email;
            user.PhoneNumber = dto.PhoneNumber;

            var res = await userManager.UpdateAsync(user);
            if (!res.Succeeded)
                return Result<EmployeeDTO>.Fail(default!, string.Join(", ", res.Errors.Select(e => e.Description)));

            // 2) الـ Roles: امسح اللي اتشالت وضيف الجداد
            var current = await userManager.GetRolesAsync(user);
            var toRemove = current.Except(dto.Roles).ToList();
            var toAdd = dto.Roles.Except(current).ToList();

            if (toRemove.Count > 0) await userManager.RemoveFromRolesAsync(user, toRemove);
            if (toAdd.Count > 0) await userManager.AddToRolesAsync(user, toAdd);

            var roles = await userManager.GetRolesAsync(user);
            return Result<EmployeeDTO>.ok(new EmployeeDTO(
                user.Id, user.DisplayName, user.UserName!, user.Email!, user.PhoneNumber, roles));
        }
    }
}
