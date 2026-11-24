using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PowerFitess.BLL.Dtos.IdentityDTO;
using PowerFitess.BLL.Services.Interfaces;
using System.Security.Claims;
using System.Threading;

namespace PowerFitnes.Controllers
{
    
    public class LoginController : BaseContrllers
    {
        private readonly ITokenServices tokenServices;
        private readonly ILoginServices loginServices;
        private readonly IAuthencServices authencServices;
        private readonly ILogger<LoginController> logger;

        public LoginController(ITokenServices tokenServices , ILoginServices loginServices , IAuthencServices authencServices,ILogger<LoginController> logger)
        {
            this.tokenServices = tokenServices;
            this.loginServices = loginServices;
            this.authencServices = authencServices;
            this.logger = logger;
        }

        // Login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<AdminDto>> LoginAsync([FromBody] LoginDto loginDto, CancellationToken ct = default) 
        {
            var result = await authencServices.LoginAsync(loginDto, ct);

            return ToActionResult(result);
        }

        // Find user by email
        [HttpGet("user")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<ActionResult<AdminDto>> FindUserByEmailAsync([FromQuery] string email, CancellationToken ct = default)
        {
            var result = await loginServices.FindUserByEmailAsync(email, ct);

            return ToActionResult(result);
        }

        // Create Admin
        [HttpPost("admin")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<AdminDto>> CreateAdminAsync([FromBody] CreateAdminDto createAdminDto, CancellationToken ct = default)
        {
            var result = await loginServices.CreateAdminAsync(createAdminDto, ct);

            return ToActionResult(result);
        }

        // Get user roles
        [HttpGet("roles")]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<string>>> GetUserRolesAsync([FromQuery] string email, CancellationToken ct = default)
        {
            var result = await loginServices.GetUserRoles(email, ct);

            return ToActionResult(result);
        }

        // Change current user's password
        [HttpPut("change-password")]
        [Authorize]
        public async Task<ActionResult<bool>> SetPassAsync(AdminDto adminDto, string Userid, string newPassword, string CurrentPassword, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await loginServices.SetPassAsync(adminDto, Userid, newPassword, CurrentPassword, ct);

            return ToActionResult(result);
        }

        // Change current user's phone number
        [HttpPut("phone")]
        [Authorize]
        public async Task<ActionResult<AdminDto>> SetUserPhoneNumberAsync(string userid, string PhoneNumber, CancellationToken ct = default)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await loginServices.SetUserPhoneNumberAsync(userId, PhoneNumber, ct);
            return ToActionResult(result);
        }
    }
}
