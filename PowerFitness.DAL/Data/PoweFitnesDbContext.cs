using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using powerFitness.DAL.Entities;
using PowerFitness.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitness.DAL.Data
{
    public class PoweFitnesDbContext : IdentityDbContext<ApplicationUser>
    {
        public PoweFitnesDbContext(DbContextOptions<PoweFitnesDbContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> members { get; set; }
        public DbSet<Plan> plans { get; set; }
        public DbSet<Attend> attends { get; set; }
        public DbSet<Payment> payments { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Membership> memberShips { get; set; }
        public DbSet<Trainer> trainers { get; set; }
        public DbSet<Booking> bookings { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<HealthRecord> healthRecords { get; set; }
        public DbSet<HealthProfile> healthProfiles { get; set; }
        public DbSet<ActiveLOg> activityLogs { get; set; }
    }
}
