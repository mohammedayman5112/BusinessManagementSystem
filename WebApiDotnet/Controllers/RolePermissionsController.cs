using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.Infrastructure;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/roles/{roleId:int}/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    /// <summary>
    /// Manage assignment of permissions to a specific role (assign/unassign).
    /// </summary>
    public class RolePermissionsController : ControllerBase
    {
        private readonly Context _context;

        public RolePermissionsController(Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Assign a permission to the specified role.
        /// </summary>
        /// <param name="roleId">Role id.</param>
        /// <param name="permissionId">Permission id to assign (in request body).</param>
        [HttpPost]
        public async Task<IActionResult> Assign(int roleId, [FromBody] int permissionId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null) return NotFound(new { message = "Role not found" });

            var permission = await _context.Permissions.FindAsync(permissionId);
            if (permission == null) return NotFound(new { message = "Permission not found" });

            var exists = await _context.RolePermissions.AnyAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);
            if (exists) return BadRequest(new { message = "Permission already assigned to role" });

            _context.RolePermissions.Add(new RolePermission { RoleId = roleId, PermissionId = permissionId });
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }

        /// <summary>
        /// Remove a permission assignment from the specified role.
        /// </summary>
        /// <param name="roleId">Role id.</param>
        /// <param name="permissionId">Permission id to remove.</param>
        [HttpDelete("{permissionId:int}")]
        public async Task<IActionResult> Unassign(int roleId, int permissionId)
        {
            var rp = await _context.RolePermissions.FirstOrDefaultAsync(x => x.RoleId == roleId && x.PermissionId == permissionId);
            if (rp == null) return NotFound(new { message = "Assignment not found" });
            _context.RolePermissions.Remove(rp);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
