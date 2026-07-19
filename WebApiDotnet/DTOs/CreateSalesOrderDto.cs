using System.Collections.Generic;

namespace WebApiDotnet.DTOs
{
    public class CreateSalesOrderDto
    {
        public int CustomerId { get; set; }
        public List<SalesOrderItemDto> Items { get; set; } = new List<SalesOrderItemDto>();
    }
}
