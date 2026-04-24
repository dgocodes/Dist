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
        app.MapGet("/products", async (
            HttpContext httpContext,
            AppDbContext db,
            int page = 1,
            int pageSize = 20,
            string? search = null,
            Guid? brandId = null,
            CancellationToken cancellationToken = default) =>
        {
            var userIdClaim = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roleClaim = httpContext.User.FindFirstValue(ClaimTypes.Role);

            page = page < 1 ? 1 : page;
            pageSize = pageSize switch
            {
                < 1 => 20,
                > 100 => 100,
                _ => pageSize
            };

            var normalizedSearch = search?.Trim();

            Guid? customerId = null;
            Guid? defaultPriceTableId = null;

            if (Guid.TryParse(userIdClaim, out var userId) && string.Equals(roleClaim, UserRole.Customer.ToString(), StringComparison.Ordinal))
            {
                var customer = await db.Customers
                    .AsNoTracking()
                    .Where(c => c.UserId == userId)
                    .Select(c => new { c.Id, c.DefaultPriceTableId })
                    .FirstOrDefaultAsync(cancellationToken);

                if (customer is not null)
                {
                    customerId = customer.Id;
                    defaultPriceTableId = customer.DefaultPriceTableId;
                }
            }

            var productsQuery = db.Products
                .AsNoTracking()
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(normalizedSearch))
            {
                productsQuery = productsQuery.Where(p =>
                    p.Name.Contains(normalizedSearch) ||
                    p.SKU.Contains(normalizedSearch));
            }

            if (brandId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.BrandId == brandId.Value);
            }

            var products = await productsQuery
                .OrderBy(p => p.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<ProductResponse>>.Success(products).ToProcessResult();
        })
        .WithName("GetProducts")
        .WithTags("Products")
        .WithSummary("Gets active products with price hierarchy (Customer > PriceTable)")
        .WithDescription("Returns active products and resolves price using customer-specific price first, then default price table price. Supports pagination and filtering by search and brandId.")
        .Produces<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK);
    }
}
