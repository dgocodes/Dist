using Dist.Api.Core.Domain;
using Dist.Api.Infrastructure.Security;

namespace Dist.Api.Infrastructure.Context;

public static class SeedData
{
    public static void Initialize(AppDbContext db, IPasswordHasher hasher)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;

        // ========== 1. USERS ==========
        var adminUser = User.Create("admin@admin.com", hasher.Hash("admin123"), UserRole.Admin).Value;
        var customerUser = User.Create("mercado.central@email.com", hasher.Hash("cliente123"), UserRole.Customer).Value;
        var secondCustomerUser = User.Create("mercearia.silva@email.com", hasher.Hash("cliente123"), UserRole.Customer).Value;

        db.Users.AddRange(adminUser, customerUser, secondCustomerUser);

        // ========== 2. PRICE TABLE ==========
        var standardPriceTable = new PriceTable(Guid.NewGuid(), "Standard B2B Table");
        db.PriceTables.Add(standardPriceTable);

        // ========== 3. CUSTOMERS ==========
        var customer = Customer.Create(customerUser.Id, "Mercado Central", "12.345.678/0001-99", standardPriceTable.Id).Value;
        customer.Approve();

        var secondCustomer = Customer.Create(secondCustomerUser.Id, "Mercearia Silva", "98.765.432/0001-11", standardPriceTable.Id).Value;
        secondCustomer.Approve();

        db.Customers.AddRange(customer, secondCustomer);

        // ========== 4. BRANDS ==========
        var cocaCola = new Brand(Guid.NewGuid(), "Coca-Cola", true);
        var nestle = new Brand(Guid.NewGuid(), "Nestlé", true);

        db.Brands.AddRange(cocaCola, nestle);

        // ========== 5. PRODUCTS ==========
        var cocaCola2L = Product.Create("Coca-Cola 2L", "CC-2L-001", cocaCola.Id, "https://via.placeholder.com/150?text=Coca-Cola+2L").Value;
        var cocaColaLata = Product.Create("Coca-Cola Lata 350ml", "CC-LATA-350", cocaCola.Id, "https://via.placeholder.com/150?text=Coca-Cola+Lata").Value;
        var leiteMoca = Product.Create("Leite Moça 395g", "LM-395G", nestle.Id, "https://via.placeholder.com/150?text=Leite+Moca").Value;

        db.Products.AddRange(cocaCola2L, cocaColaLata, leiteMoca);

        // ========== 6. PRODUCT PRICES (DEFAULT PRICE TABLE) ==========
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 8.90m, standardPriceTable.Id).Value);
        db.Prices.Add(ProductPrice.Create(cocaColaLata.Id, 3.50m, standardPriceTable.Id).Value);
        db.Prices.Add(ProductPrice.Create(leiteMoca.Id, 6.50m, standardPriceTable.Id).Value);

        // ========== 7. EXCLUSIVE PRICE FOR TEST CUSTOMER ==========
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 7.50m, customerId: customer.Id).Value);

        db.SaveChanges();
    }
}