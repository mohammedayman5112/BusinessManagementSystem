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
    /// Manage permissions: CRUD for permissions used in role-based access control.
    /// </summary>
    public class PermissionsController : ControllerBase
    {
        private readonly Context _context;

        public PermissionsController(Context context)
        {
            _context = context;
        }

        /// <summary>
        /// Get paginated list of permissions.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Permissions.AsQueryable();
            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            var result = new PagedResult<PermissionDto>
            {
                Items = items.Select(p => new PermissionDto { Id = p.Id, Name = p.Name, Description = p.Description }),
                TotalCount = total,
                PageNumber = paging.PageNumber,
                PageSize = paging.PageSize
            };
            return Ok(new ApiResponse<PagedResult<PermissionDto>> { IsSuccess = true, Data = result });
        }

        /// <summary>
        /// Get permission by id.
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.Permissions.FindAsync(id);
            if (p == null) return NotFound();
            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Data = new PermissionDto { Id = p.Id, Name = p.Name, Description = p.Description } });
        }

        /// <summary>
        /// Create a new permission.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePermissionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            if (await _context.Permissions.AnyAsync(x => x.Name == dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Permission already exists" } });

            var permission = new Permission { Name = dto.Name, Description = dto.Description };
            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Data = new PermissionDto { Id = permission.Id, Name = permission.Name, Description = permission.Description } });
        }

        /// <summary>
        /// Update an existing permission.
        /// </summary>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreatePermissionDto dto)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null) return NotFound();
            permission.Name = dto.Name;
            permission.Description = dto.Description;
            permission.UpdatedAt = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<PermissionDto> { IsSuccess = true, Data = new PermissionDto { Id = permission.Id, Name = permission.Name, Description = permission.Description } });
        }

        /// <summary>
        /// Soft-delete a permission.
        /// </summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var permission = await _context.Permissions.FindAsync(id);
            if (permission == null) return NotFound();
            permission.IsDeleted = true;
            permission.DeletedAt = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
