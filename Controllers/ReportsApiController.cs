using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UserRoles.Data;
using UserRoles.ViewModels.Api;

namespace UserRoles.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsApiController : ControllerBase
    {
        private readonly AppDbContext context;

        public ReportsApiController(AppDbContext context)
        {
            this.context = context;
        }

        [HttpPost("change-user-role")]
        public async Task<IActionResult> ChangeUserRole([FromBody] ChangeUserRoleDto model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.RoleName))
            {
                return BadRequest("Email and role are required.");
            }

            await context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.sp_ChangeUserRole @Email, @RoleName",
                new SqlParameter("@Email", model.Email),
                new SqlParameter("@RoleName", model.RoleName)
            );

            return Ok("User role changed successfully using Stored Procedure.");
        }
    }
}