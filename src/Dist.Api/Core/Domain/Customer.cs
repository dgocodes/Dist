using Dist.Api.Core.Abstractions;

namespace Dist.Api.Core.Domain;

public class Customer
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string BusinessName { get; private set; } = string.Empty;
    public string CNPJ { get; private set; } = string.Empty;
    public Guid? DefaultPriceTableId { get; private set; }
    public bool IsApproved { get; private set; }

    private Customer() { }

    public static Result<Customer> Create(Guid userId, string businessName, string cnpj, Guid? priceTableId = null)
    {
        //if (string.IsNullOrWhiteSpace(cnpj) || cnpj.Length != 14)
        //    return Result<Customer>.Failure(new Error("Customer.InvalidCNPJ", "CNPJ deve ter 14 dígitos."));

        return Result<Customer>.Success(new Customer
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            BusinessName = businessName,
            CNPJ = cnpj,
            DefaultPriceTableId = priceTableId,
            IsApproved = false // Sempre começa desaprovado
        });
    }

    public void Approve() => IsApproved = true;
}
