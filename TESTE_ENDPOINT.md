# 🔧 Teste do Endpoint de Login

## ✅ Correções Aplicadas

1. ✅ **Adicionado `.WithOpenApi()`** no endpoint de login
2. ✅ **Adicionado metadados OpenAPI**:
   - `.WithName("Login")`
   - `.WithSummary()` e `.WithDescription()`
   - `.Produces<>()` para documentar respostas
3. ✅ **Configurado AddOpenApi** com informações do documento
4. ✅ **Corrigido seed do banco** - agora executa ANTES de `app.Run()`

## 🚀 Como Testar

### 1. Execute a API
```powershell
dotnet run --project src/Dist.Api
```

### 2. Acesse o Scalar
```
https://localhost:7XXX/scalar/v1
```
ou
```
http://localhost:5XXX/scalar/v1
```

### 3. Você deve ver o endpoint `/auth/login` agora!

## 📝 Dados de Teste

**Email**: `admin@admin.com`  
**Senha**: `admin123`

### Exemplo de Request Body no Scalar:
```json
{
  "email": "admin@admin.com",
  "password": "admin123"
}
```

### Resposta Esperada (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "admin@admin.com",
  "role": "Admin"
}
```

## 🔍 O Que Estava Faltando

O Scalar/OpenAPI precisa que os endpoints tenham:

1. **`.WithOpenApi()`** - Habilita a documentação OpenAPI
2. **Metadados** - Nome, descrição, tags
3. **Produces** - Documenta os códigos de status possíveis

Sem isso, o endpoint é mapeado e funciona, mas **não aparece na documentação**!

## 📚 Outros Endpoints

Agora todos os endpoints que você criar devem seguir o mesmo padrão:

```csharp
app.MapPost("/seu-endpoint", async (Request req) =>
{
    // sua lógica
    return Results.Ok(response);
})
.WithName("NomeDoEndpoint")
.WithTags("Categoria")
.WithSummary("Descrição curta")
.WithDescription("Descrição detalhada")
.WithOpenApi()
.Produces<Response>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);
```

## 🎯 Dica Pro

Use o botão **"Try it out"** no Scalar para testar diretamente da interface!

---

**Agora seu endpoint deve aparecer no Scalar! 🎉**
