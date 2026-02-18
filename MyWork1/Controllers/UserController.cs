using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyWork1.BLL.Services;
using MyWork1.BLL.Services.IServices;
using MyWork1.DAL.Enum;
using MyWork1.Shared.Dtos.UserDto;

namespace MyWork1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            return Ok(await userService.RegisterAsync(registerDto));
        }
        [HttpGet("Login")]
        public async Task<IActionResult> Login([FromQuery] LoginDto loginDto)
        {
            var response = await userService.LoginAsync(loginDto);
            return Ok(response);
        }
        [HttpPut("user-role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssginUserRole(int userId, Role role)
        {
            await userService.AssginUserRoleAsync(userId, role);
            return Ok($"Role Qushildi {role}");
        }

    }
}
