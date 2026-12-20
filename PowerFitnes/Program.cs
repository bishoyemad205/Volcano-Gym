
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PowerFitess.BLL.Payment;
using PowerFitess.BLL.Services.Classes;
using PowerFitess.BLL.Services.Interfaces;
using PowerFitess.BLL.Utilits;
using PowerFitness.DAL.Data;
using PowerFitness.DAL.DataSeed;
using PowerFitness.DAL.Entities;
using PowerFitness.DAL.Reposiotory.Class;
using PowerFitness.DAL.Reposiotory.Interfaces;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitnes
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<PoweFitnesDbContext>(options => options.UseSqlServer
            (builder.Configuration.GetConnectionString("DefaultConnection")));




            builder.Services.AddScoped(typeof(IgenericRepo<,>), typeof(GenericRepo<,>));

            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfil>();
            });
            builder.Services.AddScoped<IAttendRepo, AttendRepo>();
            builder.Services.AddScoped<ISessionRepo, SessionRepo>();
            builder.Services.AddScoped<IPaymentRepo, PaymentRepo>();
            builder.Services.AddScoped<ITrainerRepo, TrainerRepo>();
            builder.Services.AddScoped<IBookingRepo, BookingRepo>();
            builder.Services.AddScoped<IMemberShipRepo, MemberShipRepo>();
            builder.Services.AddScoped<IPlanRepo, PlanRepo>();
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<IDashBoardRepo, DashBoardRepo>();
            builder.Services.AddScoped<IActiveLogRepo, ActivityRepo>();
            builder.Services.AddScoped<IMemberServices, MemberServices>();
            builder.Services.AddScoped<ISessionServices, SessionServices>();
            builder.Services.AddScoped<IGoalServices, GoalServices>();
            builder.Services.AddScoped<IPlanServices, PlanServices>();
            builder.Services.AddScoped<IAttendsServices, AttendsServices>();
            builder.Services.AddScoped<ITrainerServices, TrainerServices>();
            builder.Services.AddScoped<ICategoryServices, CategoryServices>();
            builder.Services.AddScoped<IMemberShipServices,MemberShipServices>();
            builder.Services.AddScoped<IhealthProfileServicescs, HealthProfileServices>();
            builder.Services.AddScoped<IHealthRecordServices, HealthRecordServices>();
            builder.Services.AddScoped<IPaymentServices,PaymentServices>();
            builder.Services.AddScoped<IunitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IPaymentGetAway, StripePaymentGetAway>();
            builder.Services.Configure<PaymentGetWaySetting>(builder.Configuration.GetSection("PaymentGetWay"));
            builder.Services.AddScoped<ILoginServices, LoginServices>();
            builder.Services.AddScoped<IAuthencServices, AuthenticaServices>();
           
            builder.Services.AddScoped<IDasboardServices, DashBoardServices>();
            builder.Services.AddScoped<IEmployeeServices, EmpolyeeServices>();
            builder.Services.AddScoped<IActivityLogServices, ActivityLogServices>();
            builder.Services.AddScoped<ITokenServices, TokenServices>();
            builder.Services.Configure<JWTSetting>(builder.Configuration.GetSection("JWTSetting"));
            builder.Services.Configure<PricingSetting>(builder.Configuration.GetSection("Pricing"));
            builder.Services.AddKeyedScoped<IDataSeeder, PlanSeeding>("Plan");
            builder.Services
        .AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = false;   // علشان Passw0rd يشتغل
            options.Password.RequireUppercase = true;
            options.Password.RequireDigit = true;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<PoweFitnesDbContext>()
        .AddDefaultTokenProviders();
            builder.Services
          .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
           .AddJwtBearer(options =>
           {
              var jwtSettings = builder.Configuration
              .GetSection("JWTSetting")
              .Get<JWTSetting>()!;

               options.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = true,
                   ValidIssuer = jwtSettings.Issuer,

                   ValidateAudience = true,
                   ValidAudience = jwtSettings.Audience,

                    ValidateLifetime = true,

                   ValidateIssuerSigningKey = true,
                     IssuerSigningKey = new SymmetricSecurityKey(
                   Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
               };
           });
            builder.Services.AddScoped<IBookingServices, BookingServices>();
            builder.Services.AddScoped<IRolesServices, RolesServices>();
            builder.Services.AddScoped<IDataSeeder, IdentityDataSeeding>();

            builder.Services.AddAuthorization();





            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header
                });
               c.AddSecurityRequirement(new OpenApiSecurityRequirement
               {
                  {
                    new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
                   Array.Empty<string>()
                  }
              });
            });



            builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p.WithOrigins("http://localhost:5173", "http://localhost:3000")   // غيّرها لعنوان الـ Front عندك
              .AllowAnyHeader().AllowAnyMethod()));


            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider.GetRequiredService<IDataSeeder>();
                await seeder.SeedAsync();
            }


            using (var scope = app.Services.CreateScope())
            {
                var seeder = scope.ServiceProvider
                    .GetRequiredKeyedService<IDataSeeder>("Plan");

                await seeder.SeedAsync();
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseCors("Frontend");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
