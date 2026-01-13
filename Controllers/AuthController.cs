using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PhoneStoreAPI.Data;
using PhoneStoreAPI.DTOs;
using PhoneStoreAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace PhoneStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _context;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration,
            AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _context = context;
        }

        // --- CÁC API ĐĂNG KÝ / ĐĂNG NHẬP GIỮ NGUYÊN ---
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var userExists = await _userManager.FindByEmailAsync(model.Email);
                if (userExists != null) return BadRequest(new { status = "Error", message = "Email đã được sử dụng!" });

                ApplicationUser user = new()
                {
                    Email = model.Email,
                    SecurityStamp = Guid.NewGuid().ToString(),
                    UserName = model.Email,
                    FullName = model.FullName,
                    CreatedDate = DateTime.Now
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (!result.Succeeded) return BadRequest(new { status = "Error", message = "Tạo tài khoản thất bại!", details = result.Errors.Select(e => e.Description) });

                string roleName = string.IsNullOrEmpty(model.Role) ? "Customer" : model.Role;
                if (!await _roleManager.RoleExistsAsync(roleName)) await _roleManager.CreateAsync(new IdentityRole(roleName));

                await _userManager.AddToRoleAsync(user, roleName);
                return Ok(new { status = "Success", message = $"Đăng ký tài khoản {roleName} thành công!" });
            }
            catch (Exception ex) { return StatusCode(500, new { status = "Error", message = ex.Message }); }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.CheckPasswordAsync(user, model.Password))
                {
                    var userRoles = await _userManager.GetRolesAsync(user);
                    var authClaims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Email!),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim("FullName", user.FullName),
                        new Claim("UserId", user.Id)
                    };
                    foreach (var userRole in userRoles) authClaims.Add(new Claim(ClaimTypes.Role, userRole));

                    var authKey = _configuration["Jwt:Key"];
                    if (string.IsNullOrEmpty(authKey)) return StatusCode(500, "JWT Key is missing");
                    var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authKey));

                    var token = new JwtSecurityToken(
                        issuer: _configuration["Jwt:Issuer"],
                        audience: _configuration["Jwt:Audience"],
                        expires: DateTime.Now.AddDays(1),
                        claims: authClaims,
                        signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
                    );

                    return Ok(new
                    {
                        token = new JwtSecurityTokenHandler().WriteToken(token),
                        expiration = token.ValidTo,
                        role = userRoles.FirstOrDefault(),
                        fullName = user.FullName,
                        email = user.Email,
                        userId = user.Id
                    });
                }
                return Unauthorized(new { status = "Error", message = "Sai tài khoản hoặc mật khẩu" });
            }
            catch (Exception ex) { return StatusCode(500, new { status = "Error", message = ex.Message }); }
        }

        // --- CÁC API QUẢN LÝ USER ---

        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await (from u in _context.Users
                               join ur in _context.UserRoles on u.Id equals ur.UserId into userRoles
                               from ur in userRoles.DefaultIfEmpty()
                               join r in _context.Roles on ur.RoleId equals r.Id into roles
                               from r in roles.DefaultIfEmpty()
                               select new
                               {
                                   u.Id,
                                   u.FullName,
                                   u.Email,
                                   Role = r.Name ?? "Customer"
                               }).ToListAsync();
            return Ok(users);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy user" });
            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded) return Ok(new { message = "Đã xóa thành công" });
            return BadRequest(new { message = "Lỗi khi xóa user" });
        }

        [HttpPost("verify-password")]
        public async Task<IActionResult> VerifyPassword([FromBody] string password) // Ở đây nhận string trần được vì body đơn giản
        {
            var userId = User.FindFirst("UserId")?.Value;
            if (userId == null) return Unauthorized();
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            var isCorrect = await _userManager.CheckPasswordAsync(user, password);
            if (!isCorrect) return BadRequest(new { message = "Mật khẩu không đúng" });
            return Ok(new { message = "Xác thực thành công" });
        }


        // [CẬP NHẬT] Dùng Class DTO để nhận Role an toàn hơn
        public class RoleUpdateDto { public string Role { get; set; } }

        [HttpPut("users/{id}/role")]
        public async Task<IActionResult> UpdateUserRole(string id, [FromBody] RoleUpdateDto model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound(new { message = "Không tìm thấy user" });

            string[] allowedRoles = { "Admin", "User", "Customer" };
            if (!allowedRoles.Contains(model.Role)) return BadRequest(new { message = "Quyền không hợp lệ" });

            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
            await _userManager.AddToRoleAsync(user, model.Role);

            return Ok(new { message = "Cập nhật quyền thành công" });
        }
    }
}