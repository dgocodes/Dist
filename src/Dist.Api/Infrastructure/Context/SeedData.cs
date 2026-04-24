using Dist.Api.Core.Domain;
using Dist.Api.Infrastructure.Security;

namespace Dist.Api.Infrastructure.Context;

public static class SeedData
{
    public static void Initialize(AppDbContext db, IPasswordHasher hasher)
    {
        db.Database.EnsureCreated();
        if (db.Users.Any()) return;

        // ========== 1. USUÁRIOS ==========
        var adminUser = User.Create("admin@admin.com", hasher.Hash("admin123"), UserRole.Admin).Value;
        var clienteUser1 = User.Create("mercado.central@email.com", hasher.Hash("cliente123"), UserRole.Customer).Value;
        var clienteUser2 = User.Create("mercearia.silva@email.com", hasher.Hash("cliente123"), UserRole.Customer).Value;
        var clienteUser3 = User.Create("supermercado.bom@email.com", hasher.Hash("cliente123"), UserRole.Customer).Value;

        db.Users.AddRange(adminUser, clienteUser1, clienteUser2, clienteUser3);

        // ========== 2. CLIENTES ==========
        var cliente1 = Customer.Create(clienteUser1.Id, "Mercado Central", "12.345.678/0001-99").Value;
        cliente1.Approve();

        var cliente2 = Customer.Create(clienteUser2.Id, "Mercearia Silva", "98.765.432/0001-11").Value;
        cliente2.Approve();

        var cliente3 = Customer.Create(clienteUser3.Id, "Supermercado Bom Preço", "11.222.333/0001-44").Value;
        cliente3.Approve();

        db.Customers.AddRange(cliente1, cliente2, cliente3);

        // ========== 3. MARCAS ==========
        var cocaCola = new Brand(Guid.NewGuid(), "Coca-Cola", true);
        var nestle = new Brand(Guid.NewGuid(), "Nestlé", true);
        var sadia = new Brand(Guid.NewGuid(), "Sadia", true);
        var knorr = new Brand(Guid.NewGuid(), "Knorr", false);
        var omo = new Brand(Guid.NewGuid(), "Omo", true);
        var nescafe = new Brand(Guid.NewGuid(), "Nescafé", true);

        db.Brands.AddRange(cocaCola, nestle, sadia, knorr, omo, nescafe);

        // ========== 4. PRODUTOS ==========
        // Bebidas
        var cocaCola2L = Product.Create("Coca-Cola 2L", "CC-2L-001", cocaCola.Id, "https://via.placeholder.com/150?text=Coca-Cola+2L").Value;
        var cocaColaLata = Product.Create("Coca-Cola Lata 350ml", "CC-LATA-350", cocaCola.Id, "https://via.placeholder.com/150?text=Coca-Cola+Lata").Value;
        var nescafe200g = Product.Create("Nescafé Tradicional 200g", "NSC-200G", nescafe.Id, "https://via.placeholder.com/150?text=Nescafe+200g").Value;

        // Alimentos
        var leiteMoca = Product.Create("Leite Moça 395g", "LM-395G", nestle.Id, "https://via.placeholder.com/150?text=Leite+Moca").Value;
        var frangoSadia = Product.Create("Frango Congelado Sadia 1kg", "FRG-1KG", sadia.Id, "https://via.placeholder.com/150?text=Frango+Sadia").Value;
        var caldoKnorr = Product.Create("Caldo Knorr Galinha 10 Cubos", "KN-CALDO-10", knorr.Id, "https://via.placeholder.com/150?text=Caldo+Knorr").Value;

        // Limpeza
        var omoLavagem = Product.Create("Omo Lavagem Perfeita 2kg", "OMO-2KG", omo.Id, "https://via.placeholder.com/150?text=Omo+2kg").Value;
        var omoPo = Product.Create("Omo Multiação Pó 1,6kg", "OMO-PO-1.6", omo.Id, "https://via.placeholder.com/150?text=Omo+Po").Value;

        db.Products.AddRange(cocaCola2L, cocaColaLata, nescafe200g, leiteMoca, frangoSadia, caldoKnorr, omoLavagem, omoPo);

        // ========== 5. TABELAS DE PREÇO ==========
        var tabelaPadrao = new PriceTable(Guid.NewGuid(), "Tabela Padrão");
        var tabelaVIP = new PriceTable(Guid.NewGuid(), "Tabela VIP");
        var tabelaPromocional = new PriceTable(Guid.NewGuid(), "Tabela Promocional");

        db.PriceTables.AddRange(tabelaPadrao, tabelaVIP, tabelaPromocional);

        // ========== 6. PREÇOS DOS PRODUTOS ==========

        // Coca-Cola 2L
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 8.90m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 8.50m, tabelaVIP.Id).Value);
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 7.99m, tabelaPromocional.Id).Value);

        // Coca-Cola Lata
        db.Prices.Add(ProductPrice.Create(cocaColaLata.Id, 3.50m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(cocaColaLata.Id, 3.20m, tabelaVIP.Id).Value);
        db.Prices.Add(ProductPrice.Create(cocaColaLata.Id, 2.99m, tabelaPromocional.Id).Value);

        // Nescafé
        db.Prices.Add(ProductPrice.Create(nescafe200g.Id, 18.90m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(nescafe200g.Id, 17.50m, tabelaVIP.Id).Value);

        // Leite Moça
        db.Prices.Add(ProductPrice.Create(leiteMoca.Id, 6.50m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(leiteMoca.Id, 6.00m, tabelaVIP.Id).Value);

        // Frango Sadia
        db.Prices.Add(ProductPrice.Create(frangoSadia.Id, 12.90m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(frangoSadia.Id, 11.90m, tabelaVIP.Id).Value);
        db.Prices.Add(ProductPrice.Create(frangoSadia.Id, 10.99m, tabelaPromocional.Id).Value);

        // Caldo Knorr
        db.Prices.Add(ProductPrice.Create(caldoKnorr.Id, 4.50m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(caldoKnorr.Id, 4.20m, tabelaVIP.Id).Value);

        // Omo Lavagem
        db.Prices.Add(ProductPrice.Create(omoLavagem.Id, 22.90m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(omoLavagem.Id, 21.50m, tabelaVIP.Id).Value);
        db.Prices.Add(ProductPrice.Create(omoLavagem.Id, 19.99m, tabelaPromocional.Id).Value);

        // Omo Pó
        db.Prices.Add(ProductPrice.Create(omoPo.Id, 16.90m, tabelaPadrao.Id).Value);
        db.Prices.Add(ProductPrice.Create(omoPo.Id, 15.50m, tabelaVIP.Id).Value);

        // ========== 7. PREÇOS PERSONALIZADOS PARA CLIENTES ==========

        // Mercado Central tem preço especial em alguns produtos
        db.Prices.Add(ProductPrice.Create(cocaCola2L.Id, 7.50m, customerId: cliente1.Id).Value);
        db.Prices.Add(ProductPrice.Create(frangoSadia.Id, 10.50m, customerId: cliente1.Id).Value);

        // Supermercado Bom Preço tem desconto em Omo
        db.Prices.Add(ProductPrice.Create(omoLavagem.Id, 18.90m, customerId: cliente3.Id).Value);

        db.SaveChanges();
    }
}