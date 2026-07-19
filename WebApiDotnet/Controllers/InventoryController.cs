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
    public class InventoryController : ControllerBase
    {
        private readonly Context _context;

        public InventoryController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.InventoryItems.Include(i => i.Product).AsQueryable();
            if (!string.IsNullOrWhiteSpace(paging.Search))
                query = query.Where(i => i.Product.Name.Contains(paging.Search));

            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(i => new InventoryItemDto { Id = i.Id, ProductId = i.ProductId, ProductName = i.Product?.Name, Quantity = i.Quantity, Location = i.Location });
            var result = new PagedResult<InventoryItemDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<InventoryItemDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.InventoryItems.Include(i => i.Product).FirstOrDefaultAsync(i => i.Id == id);
            if (item == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            return Ok(new ApiResponse<InventoryItemDto> { IsSuccess = true, Data = new InventoryItemDto { Id = item.Id, ProductId = item.ProductId, ProductName = item.Product?.Name, Quantity = item.Quantity, Location = item.Location } });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateInventoryItemDto dto)
        {
            var prod = await _context.Products.FindAsync(dto.ProductId);
            if (prod == null) return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Product not found" } });

            var item = new InventoryItem { ProductId = dto.ProductId, Quantity = dto.Quantity, Location = dto.Location };
            _context.InventoryItems.Add(item);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "InventoryItem", EntityId = item.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<InventoryItemDto> { IsSuccess = true, Data = new InventoryItemDto { Id = item.Id, ProductId = item.ProductId, ProductName = prod.Name, Quantity = item.Quantity, Location = item.Location } });
        }

        [HttpPut("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateInventoryItemDto dto)
        {
            var item = await _context.InventoryItems.FindAsync(id);
            if (item == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });

            var before = JsonSerializer.Serialize(item);
            item.ProductId = dto.ProductId;
            item.Quantity = dto.Quantity;
            item.Location = dto.Location;
            item.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Update", EntityName = "InventoryItem", EntityId = item.Id, Changes = JsonSerializer.Serialize(new { before, after = dto }), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            var prod = await _context.Products.FindAsync(item.ProductId);
            return Ok(new ApiResponse<InventoryItemDto> { IsSuccess = true, Data = new InventoryItemDto { Id = item.Id, ProductId = item.ProductId, ProductName = prod?.Name, Quantity = item.Quantity, Location = item.Location } });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.InventoryItems.FindAsync(id);
            if (item == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            item.IsDeleted = true;
            item.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Delete", EntityName = "InventoryItem", EntityId = item.Id, Changes = null, PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            return Ok(new ApiResponse<object> { IsSuccess = true });
        }
    }
}
