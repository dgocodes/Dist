using Dist.Api.Core.Abstractions;

namespace Dist.Api.Core.Domain;

public class ProductPrice
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal Value { get; private set; }
    public Guid? PriceTableId { get; private set; }
    public Guid? CustomerId { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private ProductPrice() { }

    public static Result<ProductPrice> Create(Guid productId, decimal value, Guid? priceTableId = null, Guid? customerId = null)
    {
        if (value <= 0)
            return Result<ProductPrice>.Failure(new Error("Price.InvalidValue", "O preço deve ser maior que zero."));

        return Result<ProductPrice>.Success(new ProductPrice
        {
            Id = Guid.NewGuid(),
            ProductId = productId,
            Value = value,
            PriceTableId = priceTableId,
            CustomerId = customerId,
            UpdatedAt = DateTime.UtcNow
        });
    }
}
