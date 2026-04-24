using System.Security.Claims;
using Dist.Api.Core.Abstractions;
using Dist.Api.Core.Domain;
using Dist.Api.Core.Extensions;
using Dist.Api.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Dist.Api.Features.Products;

public static class GetProducts
{
    public sealed record ProductResponse(
        Guid Id,
        string Name,
        string SKU,
        string BrandName,
        string ImageUrl,
        decimal? Price);

    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/products", async (HttpContext httpContext, AppDbContext db) =>
        {
            var userIdClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roleClaim = httpContext.User.FindFirstValue(ClaimTypes.Role);

            Guid? customerId = null;
            Guid? defaultPriceTableId = null;

            if (Guid.TryParse(userIdClaim, out var userId) && string.Equals(roleClaim, UserRole.Customer.ToString(), StringComparison.Ordinal))
            {
                var customer = await db.Customers
                    .AsNoTracking()
                    .Where(c => c.UserId == userId)
                    .Select(c => new { c.Id, c.DefaultPriceTableId })
                    .FirstOrDefaultAsync();

                if (customer is not null)
                {
                    customerId = customer.Id;
                    defaultPriceTableId = customer.DefaultPriceTableId;
                }
            }

            var products = await db.Products
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new ProductResponse(
                    p.Id,
                    p.Name,
                    p.SKU,
                    db.Brands.Where(b => b.Id == p.BrandId).Select(b => b.Name).FirstOrDefault() ?? string.Empty,
                    p.ImageUrl,
                    db.Prices
                        .Where(pp => pp.ProductId == p.Id &&
                                     ((customerId.HasValue && pp.CustomerId == customerId) ||
                                      (defaultPriceTableId.HasValue && pp.PriceTableId == defaultPriceTableId)))
                        .OrderByDescending(pp => pp.CustomerId == customerId)
                        .ThenByDescending(pp => pp.UpdatedAt)
                        .Select(pp => (decimal?)pp.Value)
                        .FirstOrDefault()))
                .ToListAsync();

            return Result<IReadOnlyList<ProductResponse>>.Success(products).ToProcessResult();
        })
        .WithName("GetProducts")
        .WithTags("Products")
        .WithSummary("Gets active products with price hierarchy (Customer > PriceTable)")
        .WithDescription("Returns active products and resolves price using customer-specific price first, then default price table price.")
        .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);
    }
}
