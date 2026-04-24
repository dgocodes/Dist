# 🌱 Database Seed

## 📊 Dados Iniciais da Aplicação

O seed foi implementado com dados realistas de uma distribuidora de alimentos e bebidas.

---

## 👥 Usuários

### Admin
- **Email**: `admin@admin.com`
- **Senha**: `admin123`
- **Role**: Admin

### Clientes
| Email | Senha | Empresa |
|-------|-------|---------|
| `mercado.central@email.com` | `cliente123` | Mercado Central |
| `mercearia.silva@email.com` | `cliente123` | Mercearia Silva |
| `supermercado.bom@email.com` | `cliente123` | Supermercado Bom Preço |

---

## 🏢 Clientes (Empresas)

| Nome | CNPJ | Status |
|------|------|--------|
| Mercado Central | 12.345.678/0001-99 | ✅ Aprovado |
| Mercearia Silva | 98.765.432/0001-11 | ✅ Aprovado |
| Supermercado Bom Preço | 11.222.333/0001-44 | ✅ Aprovado |

---

## 🏭 Marcas

| Marca | É Parceiro? |
|-------|-------------|
| Coca-Cola | ✅ Sim |
| Nestlé | ✅ Sim |
| Sadia | ✅ Sim |
| Knorr | ❌ Não |
| Omo | ✅ Sim |
| Nescafé | ✅ Sim |

---

## 📦 Produtos

### Bebidas
- **Coca-Cola 2L** (SKU: CC-2L-001)
- **Coca-Cola Lata 350ml** (SKU: CC-LATA-350)
- **Nescafé Tradicional 200g** (SKU: NSC-200G)

### Alimentos
- **Leite Moça 395g** (SKU: LM-395G)
- **Frango Congelado Sadia 1kg** (SKU: FRG-1KG)
- **Caldo Knorr Galinha 10 Cubos** (SKU: KN-CALDO-10)

### Limpeza
- **Omo Lavagem Perfeita 2kg** (SKU: OMO-2KG)
- **Omo Multiação Pó 1,6kg** (SKU: OMO-PO-1.6)

---

## 💰 Tabelas de Preço

### 1. Tabela Padrão
Preço normal para clientes regulares

### 2. Tabela VIP
Preços com desconto para clientes especiais

### 3. Tabela Promocional
Preços promocionais em produtos selecionados

---

## 💵 Preços dos Produtos

### Coca-Cola 2L
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 8,90 |
| VIP | R$ 8,50 |
| Promocional | R$ 7,99 |

### Coca-Cola Lata 350ml
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 3,50 |
| VIP | R$ 3,20 |
| Promocional | R$ 2,99 |

### Nescafé 200g
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 18,90 |
| VIP | R$ 17,50 |

### Leite Moça 395g
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 6,50 |
| VIP | R$ 6,00 |

### Frango Sadia 1kg
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 12,90 |
| VIP | R$ 11,90 |
| Promocional | R$ 10,99 |

### Caldo Knorr
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 4,50 |
| VIP | R$ 4,20 |

### Omo Lavagem Perfeita 2kg
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 22,90 |
| VIP | R$ 21,50 |
| Promocional | R$ 19,99 |

### Omo Pó 1,6kg
| Tabela | Preço |
|--------|-------|
| Padrão | R$ 16,90 |
| VIP | R$ 15,50 |

---

## 🎯 Preços Personalizados por Cliente

### Mercado Central
- **Coca-Cola 2L**: R$ 7,50 (preço especial)
- **Frango Sadia 1kg**: R$ 10,50 (preço especial)

### Supermercado Bom Preço
- **Omo Lavagem Perfeita 2kg**: R$ 18,90 (preço especial)

---

## 🔄 Como o Seed Funciona

O seed é executado automaticamente quando a aplicação inicia, no arquivo `Program.cs`:

```csharp
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var hasher = services.GetRequiredService<IPasswordHasher>();
    SeedData.Initialize(context, hasher);
}
```

### Regras:
- ✅ Executa apenas se o banco estiver vazio (`if (db.Users.Any()) return;`)
- ✅ Cria o banco automaticamente (`db.Database.EnsureCreated()`)
- ✅ Popula todas as tabelas com dados de teste
- ✅ Senhas são hasheadas com Argon2id

---

## 🧪 Cenários de Teste

### 1. Login como Admin
```json
{
  "email": "admin@admin.com",
  "password": "admin123"
}
```

### 2. Login como Cliente
```json
{
  "email": "mercado.central@email.com",
  "password": "cliente123"
}
```

### 3. Consultar Produtos por Marca
- Filtrar produtos da marca "Coca-Cola"
- Filtrar produtos da marca "Nestlé"

### 4. Verificar Preços
- Consultar preço da Coca-Cola 2L na Tabela Padrão (R$ 8,90)
- Consultar preço da Coca-Cola 2L na Tabela VIP (R$ 8,50)
- Consultar preço especial para Mercado Central (R$ 7,50)

### 5. Listar Clientes Aprovados
- Todos os 3 clientes devem estar com status "Aprovado"

---

## 📝 Observações

- **Banco In-Memory**: Os dados são perdidos quando a aplicação reinicia
- **Imagens**: URLs placeholder (via.placeholder.com)
- **Preços**: Valores realistas do mercado brasileiro
- **CNPJs**: Fictícios, apenas para exemplo
- **Senhas**: Todas hasheadas com Argon2id + Pepper

---

## 🚀 Próximos Passos

Agora que você tem dados de teste, pode:

1. ✅ Implementar endpoints de consulta de produtos
2. ✅ Criar endpoints de busca por marca
3. ✅ Implementar lógica de preços personalizados
4. ✅ Desenvolver carrinho de compras
5. ✅ Criar sistema de pedidos

---

**Seed completo e pronto para uso! 🎉**
