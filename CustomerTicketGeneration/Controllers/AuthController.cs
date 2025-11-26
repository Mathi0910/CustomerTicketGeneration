using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using CustomerTicketGeneration.Helpers;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.DTOs.AuthDtos.cs;

namespace TicketGenerationSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _roleManager = roleManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (dto == null) return BadRequest("Invalid request");

                var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, Name = dto.Name, IsActive = true };

                var result = await _userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return BadRequest(result.Errors);

                // Ensure role exists and assign
                var role = string.IsNullOrWhiteSpace(dto.Role) ? "Customer" : dto.Role;
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));

                await _userManager.AddToRoleAsync(user, role);

                return Ok(new { message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                // log exception
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(dto.Email);
                if (user == null || !user.IsActive)
                    return Unauthorized("Invalid credentials");

                var signInResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: false);
                if (!signInResult.Succeeded) return Unauthorized("Invalid credentials");

                var roles = await _userManager.GetRolesAsync(user);
                var token = _tokenService.CreateToken(user, roles, out DateTime expiration);

                var response = new AuthResponseDto
                {
                    Token = token,
                    Expiration = expiration,
                    Email = user.Email,
                    Role = roles.FirstOrDefault() ?? "Customer"
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                // log
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
