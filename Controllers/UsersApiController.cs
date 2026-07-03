using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using UserRoles.Models;

namespace UserRoles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersApiController : ControllerBase
    {
        private readonly UserManager<Users> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public UsersApiController(UserManager<Users> userManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        public class UserRequest
        {
            public string? FullName { get; set; }
            public string? Email { get; set; }
            public string? PhoneNumber { get; set; }
            public string? Address { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string? Role { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = userManager.Users.ToList();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);

                result.Add(new
                {
                    user.Id,
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    user.Address,
                    user.DateOfBirth,
                    user.CreatedAt,
                    Role = roles.FirstOrDefault() ?? "User"
                });
            }

            return Ok(result);
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var users = userManager.Users.ToList();

            int totalUsers = users.Count;
            int totalAdmins = 0;

            foreach (var user in users)
            {
                if (await userManager.IsInRoleAsync(user, "Admin"))
                {
                    totalAdmins++;
                }
            }

            return Ok(new
            {
                totalUsers,
                totalAdmins
            });
        }

        [HttpGet("registrations-by-day")]
        public IActionResult GetRegistrationsByDay()
        {
            var data = userManager.Users
                .Where(u => u.CreatedAt.Year > 1)
                .AsEnumerable()
                .GroupBy(u => u.CreatedAt.Date)
                .Select(g => new
                {
                    date = g.Key.ToString("yyyy-MM-dd"),
                    count = g.Count()
                })
                .OrderBy(x => x.date)
                .ToList();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var roles = await userManager.GetRolesAsync(user);

            return Ok(new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.Address,
                user.DateOfBirth,
                user.CreatedAt,
                Role = roles.FirstOrDefault() ?? "User"
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest("Invalid user data.");
            }

            var user = new Users
            {
                FullName = request.FullName,
                Email = request.Email,
                UserName = request.Email,
                NormalizedUserName = request.Email.ToUpper(),
                NormalizedEmail = request.Email.ToUpper(),
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                DateOfBirth = request.DateOfBirth,
                CreatedAt = DateTime.Now
            };

            var result = await userManager.CreateAsync(user, "User@123");

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var roleName = string.IsNullOrWhiteSpace(request.Role) ? "User" : request.Role;

            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            await userManager.AddToRoleAsync(user, roleName);

            return Ok("User created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UserRequest updatedUser)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            user.FullName = updatedUser.FullName;
            user.Email = updatedUser.Email;
            user.UserName = updatedUser.Email;
            user.NormalizedUserName = updatedUser.Email?.ToUpper();
            user.NormalizedEmail = updatedUser.Email?.ToUpper();
            user.PhoneNumber = updatedUser.PhoneNumber;
            user.Address = updatedUser.Address;
            user.DateOfBirth = updatedUser.DateOfBirth;

            var result = await userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            if (!string.IsNullOrWhiteSpace(updatedUser.Role))
            {
                var currentRoles = await userManager.GetRolesAsync(user);

                if (currentRoles.Any())
                {
                    await userManager.RemoveFromRolesAsync(user, currentRoles);
                }

                if (!await roleManager.RoleExistsAsync(updatedUser.Role))
                {
                    await roleManager.CreateAsync(new IdentityRole(updatedUser.Role));
                }

                await userManager.AddToRoleAsync(user, updatedUser.Role);
            }

            return Ok("User updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var result = await userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            return Ok("User deleted successfully.");
        }
    }
}