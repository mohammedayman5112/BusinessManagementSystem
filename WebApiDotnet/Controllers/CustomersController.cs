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
    public class CustomersController : ControllerBase
    {
        private readonly Context _context;

        public CustomersController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Customers.AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(c => c.Name.Contains(paging.Search) || (c.Email != null && c.Email.Contains(paging.Search)));

            if (!string.IsNullOrWhiteSpace(paging.SortBy) && paging.SortBy.Equals("name", System.StringComparison.OrdinalIgnoreCase))
                query = query.OrderBy(c => c.Name);

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(c => new CustomerDto { Id = c.Id, Name = c.Name, Email = c.Email, Phone = c.Phone, Address = c.Address });
            var result = new PagedResult<CustomerDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<CustomerDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _context.Customers.FindAsync(id);
            if (c == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<CustomerDto> { IsSuccess = true, Data = new CustomerDto { Id = c.Id, Name = c.Name, Email = c.Email, Phone = c.Phone, Address = c.Address } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateCustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var customer = new Customer { Name = dto.Name, Email = dto.Email, Phone = dto.Phone, Address = dto.Address };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "Customer", EntityId = customer.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<CustomerDto> { IsSuccess = true, Data = new CustomerDto { Id = customer.Id, Name = customer.Name, Email = customer.Email, Phone = customer.Phone, Address = customer.Address } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateCustomerDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(customer);
            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.Address = dto.Address;
            customer.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "Customer", EntityId = customer.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<CustomerDto> { IsSuccess = true, Data = new CustomerDto { Id = customer.Id, Name = customer.Name, Email = customer.Email, Phone = customer.Phone, Address = customer.Address } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            customer.IsDeleted = true;
            customer.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "Customer", EntityId = customer.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
