// Controllers/UsersController.cs
using CustomerTicketGeneration.DTOs;
using CustomerTicketGeneration.DTOs.UserDtos.cs;
using CustomerTicketGeneration.Models;
using CustomerTicketGeneration.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CustomerTicketGeneration.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepo;
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(IUserRepository userRepo, UserManager<ApplicationUser> userManager)
        {
            _userRepo = userRepo;
            _userManager = userManager;
        }

        // GET api/users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _userRepo.GetAllAsync();
                // fill roles
                var userList = new List<UserListDto>();
                foreach (var u in users)
                {
                    var appUser = await _userManager.FindByIdAsync(u.Id);
                    var roles = appUser != null ? await _userManager.GetRolesAsync(appUser) : new List<string>();
                    u.Role = roles.FirstOrDefault() ?? "Customer";
                    userList.Add(u);
                }

                return Ok(userList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // PUT api/users/{id}/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(string id, [FromBody] UpdateUserStatusDto dto)
        {
            try
            {
                var result = await _userRepo.UpdateStatusAsync(id, dto.IsActive);
                if (!result) return NotFound(new { message = "User not found or update failed" });
                return Ok(new { message = "User status updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
