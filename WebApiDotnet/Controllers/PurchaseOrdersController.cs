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
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly Context _context;

        public PurchaseOrdersController(Context context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PaginationParams paging)
        {
            var query = _context.PurchaseOrders.Include(p => p.Items).AsQueryable();
            var total = await query.CountAsync();
            var items = await query.Skip((paging.PageNumber - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();

            var dtoItems = items.Select(p => new PurchaseOrderDto { Id = p.Id, OrderNumber = p.OrderNumber, SupplierId = p.SupplierId, TotalAmount = p.TotalAmount, Items = p.Items.Select(i => new PurchaseOrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList() });
            var result = new PagedResult<PurchaseOrderDto> { Items = dtoItems, TotalCount = total, PageNumber = paging.PageNumber, PageSize = paging.PageSize };
            return Ok(new ApiResponse<PagedResult<PurchaseOrderDto>> { IsSuccess = true, Data = result });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _context.PurchaseOrders.Include(po => po.Items).FirstOrDefaultAsync(po => po.Id == id);
            if (p == null) return NotFound(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Not found" } });
            var dto = new PurchaseOrderDto { Id = p.Id, OrderNumber = p.OrderNumber, SupplierId = p.SupplierId, TotalAmount = p.TotalAmount, Items = p.Items.Select(i => new PurchaseOrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList() };
            return Ok(new ApiResponse<PurchaseOrderDto> { IsSuccess = true, Data = dto });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseOrderDto dto)
        {
            var supplier = await _context.Suppliers.FindAsync(dto.SupplierId);
            if (supplier == null) return BadRequest(new ApiResponse<object> { IsSuccess = false, Errors = new[] { "Supplier not found" } });

            var po = new PurchaseOrder { OrderNumber = System.Guid.NewGuid().ToString("N"), SupplierId = dto.SupplierId };
            decimal total = 0;
            foreach (var it in dto.Items)
            {
                var prod = await _context.Products.FindAsync(it.ProductId);
                if (prod == null) continue;
                var poi = new PurchaseOrderItem { ProductId = it.ProductId, Quantity = it.Quantity, UnitPrice = it.UnitPrice };
                po.Items.Add(poi);
                total += it.Quantity * it.UnitPrice;
            }
            po.TotalAmount = total;
            _context.PurchaseOrders.Add(po);
            await _context.SaveChangesAsync();

            _context.AuditLogs.Add(new AuditLog { Action = "Create", EntityName = "PurchaseOrder", EntityId = po.Id, Changes = JsonSerializer.Serialize(dto), PerformedBy = User?.Identity?.Name });
            await _context.SaveChangesAsync();

            var dtoOut = new PurchaseOrderDto { Id = po.Id, OrderNumber = po.OrderNumber, SupplierId = po.SupplierId, TotalAmount = po.TotalAmount, Items = po.Items.Select(i => new PurchaseOrderItemDto { ProductId = i.ProductId, Quantity = i.Quantity, UnitPrice = i.UnitPrice }).ToList() };
            return Ok(new ApiResponse<PurchaseOrderDto> { IsSuccess = true, Data = dtoOut });
        }
    }
}
