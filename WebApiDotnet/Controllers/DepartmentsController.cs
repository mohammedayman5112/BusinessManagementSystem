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
    public class DepartmentsController : ControllerBase
    {
        private readonly Context _context;

        public DepartmentsController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Departments.AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(d => d.name != null && d.name.Contains(paging.Search));

            // sorting
            if (!string.IsNullOrWhiteSpace(paging.SortBy))
            {
                if (paging.SortBy.Equals("name", System.StringComparison.OrdinalIgnoreCase))
                {
                    query = query.OrderBy(d => d.name);
                }
            }

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(d => new DepartmentDto { Id = d.Id, Name = d.name, ManagerName = d.ManagerName });
            var result = new PagedResult<DepartmentDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<DepartmentDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var d = await _context.Departments.FindAsync(id);
            if (d == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<DepartmentDto> { IsSuccess = true, Data = new DepartmentDto { Id = d.Id, Name = d.name, ManagerName = d.ManagerName } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateDepartmentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var dept = new Department { name = dto.Name, ManagerName = dto.ManagerName };
            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();

            // audit
            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "Department", EntityId = dept.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<DepartmentDto> { IsSuccess = true, Data = new DepartmentDto { Id = dept.Id, Name = dept.name, ManagerName = dept.ManagerName } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateDepartmentDto dto)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(new { dept.name, dept.ManagerName });
            dept.name = dto.Name;
            dept.ManagerName = dto.ManagerName;
            dept.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "Department", EntityId = dept.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<DepartmentDto> { IsSuccess = true, Data = new DepartmentDto { Id = dept.Id, Name = dept.name, ManagerName = dept.ManagerName } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            dept.IsDeleted = true;
            dept.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "Department", EntityId = dept.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
