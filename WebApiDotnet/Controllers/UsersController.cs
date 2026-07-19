using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiDotnet.DTOs;
using Microsoft.AspNetCore.Identity;
using WebApiDotnet.Infrastructure;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    /// <summary>
    /// Controller to manage users. Administrator-only: list, view, update, change password and soft-delete users.
    /// </summary>
    public class UsersController : ControllerBase
    {
        private readonly Context _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UsersController(Context context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        /// <summary>
        /// Get a paginated list of users with optional search.
        /// </summary>
        /// <param name="paging">Pagination and search parameters.</param>
        /// <returns>Paged list of users.</returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
            {
                query = query.Where(u => u.UserName.Contains(paging.Search) || u.Email.Contains(paging.Search));
            }
            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
            var dtoItems = items.Select(u => new UserListDto { Id = u.Id, UserName = u.UserName, Email = u.Email, Role = u.Role });
            var result = new PagedResult<UserListDto>
            {
                Items = dtoItems,
                TotalCount = total,
                PageNumber = paging.PageNumber,
                PageSize = paging.PageSize
            };
            return Ok(new ApiResponse<PagedResult<UserListDto>> { IsSuccess = true, Data = result });
        }

        /// <summary>
        /// Get a user by id.
        /// </summary>
        /// <param name="id">User id.</param>
        /// <returns>User details.</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return Ok(new ApiResponse<UserListDto> { IsSuccess = true, Data = new UserListDto { Id = user.Id, UserName = user.UserName, Email = user.Email, Role = user.Role } });
        }

        /// <summary>
        /// Update user basic info and role.
        /// </summary>
        /// <param name="id">User id.</param>
        /// <param name="dto">Updated user data.</param>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserListDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.Role = dto.Role;
            user.UpdatedAt = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<UserListDto> { IsSuccess = true, Data = dto });
        }

        /// <summary>
        /// Change a user's password.
        /// </summary>
        /// <param name="id">User id.</param>
        /// <param name="newPassword">New password string.</param>
        [HttpPost("{id:int}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] string newPassword)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }

        /// <summary>
        /// Soft-delete a user by id.
        /// </summary>
        /// <param name="id">User id.</param>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();
            user.IsDeleted = true;
            user.DeletedAt = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
