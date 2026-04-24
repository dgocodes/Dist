using Dist.Api.Core.Abstractions;

namespace Dist.Api.Core.Domain;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string SKU { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public Guid BrandId { get; private set; }
    public bool IsActive { get; private set; }

    private Product() { }

    public static Result<Product> Create(string name, string sku, Guid brandId, string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result<Product>.Failure(new Error("Product.EmptyName", "O nome do produto é obrigatório."));

        return Result<Product>.Success(new Product
        {
            Id = Guid.NewGuid(),
            Name = name,
            SKU = sku,
            BrandId = brandId,
            ImageUrl = imageUrl,
            IsActive = true
        });
    }
}
