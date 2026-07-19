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
    public class SuppliersController : ControllerBase
    {
        private readonly Context _context;

        public SuppliersController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Suppliers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(s => s.Name.Contains(paging.Search) || (s.ContactName != null && s.ContactName.Contains(paging.Search)));

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(s => new SupplierDto { Id = s.Id, Name = s.Name, ContactName = s.ContactName, Phone = s.Phone, Email = s.Email });
            var result = new PagedResult<SupplierDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<SupplierDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _context.Suppliers.FindAsync(id);
            if (s == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<SupplierDto> { IsSuccess = true, Data = new SupplierDto { Id = s.Id, Name = s.Name, ContactName = s.ContactName, Phone = s.Phone, Email = s.Email } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateSupplierDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var supplier = new Supplier { Name = dto.Name, ContactName = dto.ContactName, Phone = dto.Phone, Email = dto.Email };
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "Supplier", EntityId = supplier.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<SupplierDto> { IsSuccess = true, Data = new SupplierDto { Id = supplier.Id, Name = supplier.Name, ContactName = supplier.ContactName, Phone = supplier.Phone, Email = supplier.Email } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateSupplierDto dto)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(supplier);
            supplier.Name = dto.Name;
            supplier.ContactName = dto.ContactName;
            supplier.Phone = dto.Phone;
            supplier.Email = dto.Email;
            supplier.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "Supplier", EntityId = supplier.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<SupplierDto> { IsSuccess = true, Data = new SupplierDto { Id = supplier.Id, Name = supplier.Name, ContactName = supplier.ContactName, Phone = supplier.Phone, Email = supplier.Email } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            supplier.IsDeleted = true;
            supplier.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "Supplier", EntityId = supplier.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
