using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderPortal.Api.Contracts;
using OrderPortal.Api.Data;

namespace OrderPortal.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController(OrderPortalDbContext db) : ControllerBase
{
    [HttpGet("{customerId:int}/price-list")]
    public async Task<IActionResult> GetPriceList(int customerId)
    {
        var customerExists = await db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
        {
            return NotFound();
        }

        var priceList = await db.CustomerPrices
            .Where(cp => cp.CustomerId == customerId)
            .Join(db.Products, cp => cp.ProductId, p => p.Id,
                (cp, p) => new { p.Id, Item = new PriceListItem(p.Sku, p.Name, p.Unit, cp.Price) })
            .OrderBy(x => x.Id)
            .Select(x => x.Item)
            .ToListAsync();

        return Ok(priceList);
    }
}
