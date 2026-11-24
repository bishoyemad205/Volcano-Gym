using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.DataSeed
{
    public class IdentityDataSeeding : IDataSeeder
    {
        private readonly PoweFitnesDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ILogger<IdentityDataSeeding> logger;

        public IdentityDataSeeding(PoweFitnesDbContext dbContext 
            , UserManager<ApplicationUser> userManager
            , RoleManager<IdentityRole> roleManager
            , ILogger<IdentityDataSeeding> logger 
            )
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
            this.roleManager = roleManager;
            this.logger = logger;
        }

        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var PendingMigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
                if (PendingMigration.Any())
                    await dbContext.Database.MigrateAsync(ct);
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                if (!await roleManager.RoleExistsAsync("SuperAdmin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }

                var Admin = new ApplicationUser()
                {
                    DisplayName = "BishoyEmad",
                    PhoneNumber = "01222639261",
                    Email = "BishoyEmad205@Gmail.com",
                    UserName = "BeshoyEmad",
                };

                var CreateUser = await userManager.CreateAsync(Admin, "Passw0rd");
                if (CreateUser.Succeeded)
                {
                    await userManager.AddToRoleAsync(Admin, "SuperAdmin");
                }
                else
                {
                    var Error = string.Join('/', CreateUser.Errors.Select(e => e.Description));
                    logger.LogWarning($"Can not seed Default{Error}");
                }
            }
            catch (Exception ex)
            {

                logger.LogError(ex, "Identity DataSeeder Failed");
                return;
            }


            


        }
    }
}
