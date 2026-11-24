using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PowerFitess.BLL.Common;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Services.Classes
{
    public class RolesServices : IRolesServices
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;

        public RolesServices(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)

        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }
        public async Task<Result<RolesDto>> CreateAsync(string name)
        {
            name = name.Trim();
            if (await roleManager.RoleExistsAsync(name))
                return Result<RolesDto>.Fail(default!, "Role already exists");

            var res = await roleManager.CreateAsync(new IdentityRole(name));
            if (!res.Succeeded)
                return Result<RolesDto>.Fail(default!, string.Join(", ", res.Errors.Select(e => e.Description)));

            var role = await roleManager.FindByNameAsync(name);
            return Result<RolesDto>.ok(new RolesDto(role!.Id, role.Name!, 0));
        }

        public async Task<Result<bool>> DeleteAsync(string id)
        {
            var role = await roleManager.FindByIdAsync(id);
            if (role is null) return Result<bool>.NotFound(false, "Role not found");

            var users = await userManager.GetUsersInRoleAsync(role.Name!);
            if (users.Count > 0)
                return Result<bool>.Fail(false, $"{users.Count} users have this role. Remove it from them first.");

            var res = await roleManager.DeleteAsync(role);
            return res.Succeeded ? Result<bool>.ok(true)
                : Result<bool>.Fail(false, string.Join(", ", res.Errors.Select(e => e.Description)));
        }

        public async Task<Result<IEnumerable<RolesDto>>> GetAllAsync()
        {
            var roles = await roleManager.Roles.AsNoTracking().ToListAsync();
            var list = new List<RolesDto>();
            foreach (var r in roles)
            {
                var users = await userManager.GetUsersInRoleAsync(r.Name!);
                list.Add(new RolesDto(r.Id, r.Name!, users.Count));
            }
            return Result<IEnumerable<RolesDto>>.ok(list);
        }
    }
    public record RolesDto (string Id, string Name, int UsersCount);
}
