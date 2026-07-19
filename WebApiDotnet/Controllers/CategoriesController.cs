using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebApiDotnet.DTOs;
using WebApiDotnet.Infrastructure;
using WebApiDotnet.Models;

namespace WebApiDotnet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly Context _context;

        public CategoriesController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Categories.AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(c => c.Name.Contains(paging.Search));

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(c => new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description });
            var result = new PagedResult<CategoryDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<CategoryDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _context.Categories.FindAsync(id);
            if (c == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<CategoryDto> { IsSuccess = true, Data = new CategoryDto { Id = c.Id, Name = c.Name, Description = c.Description } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var cat = new Category { Name = dto.Name, Description = dto.Description };
            _context.Categories.Add(cat);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "Category", EntityId = cat.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<CategoryDto> { IsSuccess = true, Data = new CategoryDto { Id = cat.Id, Name = cat.Name, Description = cat.Description } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateCategoryDto dto)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(cat);
            cat.Name = dto.Name;
            cat.Description = dto.Description;
            cat.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "Category", EntityId = cat.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<CategoryDto> { IsSuccess = true, Data = new CategoryDto { Id = cat.Id, Name = cat.Name, Description = cat.Description } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            cat.IsDeleted = true;
            cat.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "Category", EntityId = cat.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
