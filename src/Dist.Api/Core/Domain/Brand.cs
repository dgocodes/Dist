namespace Dist.Api.Core.Domain;

public class Brand(Guid id, string name, bool isPartner)
{
    public Guid Id { get; private set; } = id;
    public string Name { get; private set; } = name;
    public bool IsPartner { get; private set; } = isPartner;
}
