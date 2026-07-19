using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.DTOs;
using WebApiDotnet.Infrastructure;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    /// <summary>
    /// Controller to manage roles. Allows administrators to list, create, update and soft-delete roles.
    /// </summary>
    public class RolesController : ControllerBase
    {
        private readonly Context _context;

        public RolesController(Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Get a paginated list of roles.
        /// </summary>
        /// <param name="paging">Pagination parameters (page number, page size, optional search).</param>
        /// <returns>Paged list of RoleDto.</returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Roles.AsQueryable();
            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            var result = new PagedResult<RoleDto>
            {
                Items = items.Select(r => new RoleDto { Id = r.Id, Name = r.Name, Description = r.Description }),
                TotalCount = total,
                PageNumber = paging.PageNumber,
                PageSize = paging.PageSize
            };
            return Ok(new ApiResponse<PagedResult<RoleDto>> { IsSuccess = true, Data = result });
        }

        /// <summary>
        /// Create a new role.
        /// </summary>
        /// <param name="dto">Role payload.</param>
        /// <returns>Created role DTO.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var exists = await _context.Roles.AnyAsync(r => r.Name == dto.Name);
            if (exists)
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Role already exists" } });

            var role = new Role { Name = dto.Name, Description = dto.Description };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<RoleDto> { IsSuccess = true, Data = new RoleDto { Id = role.Id, Name = role.Name, Description = role.Description } });
        }

        /// <summary>
        /// Update an existing role by id.
        /// </summary>
        /// <param name="id">Role id.</param>
        /// <param name="dto">Updated role payload.</param>
        /// <returns>Updated role DTO.</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateRoleDto dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();
            role.Name = dto.Name;
            role.Description = dto.Description;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<RoleDto> { IsSuccess = true, Data = new RoleDto { Id = role.Id, Name = role.Name, Description = role.Description } });
        }

        /// <summary>
        /// Soft-delete a role by id.
        /// </summary>
        /// <param name="id">Role id.</param>
        /// <returns>Operation result.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return NotFound();
            role.IsDeleted = true;
            role.DeletedAt = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
