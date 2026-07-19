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
    public class ProductsController : ControllerBase
    {
        private readonly Context _context;

        public ProductsController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.Products.Include(p => p.Category).Include(p => p.Supplier).AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(p => p.Name.Contains(paging.Search) || (p.Description != null && p.Description.Contains(paging.Search)));

            if (!string.IsNullOrWhiteSpace(paging.SortBy))
            {
                if (paging.SortBy.Equals("price", System.StringComparison.OrdinalIgnoreCase))
                    query = query.OrderBy(p => p.Price);
                else if (paging.SortBy.Equals("name", System.StringComparison.OrdinalIgnoreCase))
                    query = query.OrderBy(p => p.Name);
            }

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(p => new ProductDto { Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, CategoryId = p.CategoryId, SupplierId = p.SupplierId });
            var result = new PagedResult<ProductDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<ProductDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<ProductDto> { IsSuccess = true, Data = new ProductDto { Id = p.Id, Name = p.Name, Description = p.Description, Price = p.Price, CategoryId = p.CategoryId, SupplierId = p.SupplierId } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Name is required" } });

            var prod = new Product { Name = dto.Name, Description = dto.Description, Price = dto.Price, CategoryId = dto.CategoryId, SupplierId = dto.SupplierId };
            _context.Products.Add(prod);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "Product", EntityId = prod.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<ProductDto> { IsSuccess = true, Data = new ProductDto { Id = prod.Id, Name = prod.Name, Description = prod.Description, Price = prod.Price, CategoryId = prod.CategoryId, SupplierId = prod.SupplierId } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateProductDto dto)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(prod);
            prod.Name = dto.Name;
            prod.Description = dto.Description;
            prod.Price = dto.Price;
            prod.CategoryId = dto.CategoryId;
            prod.SupplierId = dto.SupplierId;
            prod.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "Product", EntityId = prod.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<ProductDto> { IsSuccess = true, Data = new ProductDto { Id = prod.Id, Name = prod.Name, Description = prod.Description, Price = prod.Price, CategoryId = prod.CategoryId, SupplierId = prod.SupplierId } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var prod = await _context.Products.FindAsync(id);
            if (prod == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            prod.IsDeleted = true;
            prod.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "Product", EntityId = prod.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
