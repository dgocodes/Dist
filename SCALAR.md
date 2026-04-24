# 🚀 Scalar API Documentation

O Scalar foi implementado com sucesso na sua API! Ele fornece uma interface moderna e interativa para testar seus endpoints.

## 📍 Como Acessar

1. **Execute a aplicação**:
   ```bash
   dotnet run --project src/Dist.Api
   ```

2. **Acesse o Scalar UI**:
   ```
   https://localhost:<porta>/scalar/v1
   ```

   Ou simplesmente:
   ```
   http://localhost:<porta>/scalar/v1
   ```

## 🎨 Tema Configurado

- **Tema**: Deep Space (escuro e moderno)
- **Cliente HTTP padrão**: C# HttpClient

## ✨ Funcionalidades do Scalar

### 1. **Testar Endpoints Interativamente**
- ✅ Visualize todos os endpoints disponíveis
- ✅ Envie requisições diretamente da interface
- ✅ Veja respostas em tempo real

### 2. **Autenticação JWT**
Para testar endpoints autenticados:

1. Faça login no endpoint `/auth/login`:
   ```json
   {
     "email": "admin@admin.com",
     "password": "admin123"
   }
   ```

2. Copie o token JWT retornado

3. No Scalar, clique em **"Auth"** ou **"🔒"**

4. Selecione **"Bearer Token"**

5. Cole o token no campo

6. Agora você pode testar endpoints protegidos!

### 3. **Geração de Código**
- ✅ Gera código de exemplo em várias linguagens
- ✅ C# HttpClient configurado como padrão
- ✅ Copie e cole o código gerado no seu projeto

### 4. **Documentação Automática**
- ✅ Lê automaticamente seu OpenAPI/Swagger
- ✅ Exibe parâmetros, schemas e exemplos
- ✅ Validação de requisições em tempo real

## 🛠️ Configuração Atual

```csharp
app.MapScalarApiReference(options =>
{
    options
        .WithTitle("API Distribuidora")
        .WithTheme(ScalarTheme.DeepSpace)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
});
```

## 🎯 Endpoints Disponíveis

Atualmente sua API possui:

- `GET /` - Health check
- `POST /auth/login` - Autenticação

Conforme você adicionar mais endpoints, eles aparecerão automaticamente no Scalar!

## 🔧 Personalizações Disponíveis

### Alterar Tema
```csharp
.WithTheme(ScalarTheme.DeepSpace)  // Padrão
// Outras opções:
// ScalarTheme.Light
// ScalarTheme.Dark
// ScalarTheme.Saturn
// ScalarTheme.Kepler
// ScalarTheme.Mars
// ScalarTheme.BluePlanet
```

### Alterar Cliente HTTP Padrão
```csharp
.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
// Outras opções de Target:
// ScalarTarget.JavaScript, ScalarTarget.Python, etc.
```

### Adicionar Descrição
```csharp
.WithDescription("API completa para gerenciamento de distribuidora")
```

### Adicionar Informações de Contato
```csharp
.WithContactEmail("contato@distribuidora.com")
.WithContactName("Equipe de Desenvolvimento")
.WithContactUrl("https://distribuidora.com")
```

## 🌐 Ambientes

O Scalar está configurado para rodar **apenas em Development**:

```csharp
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => { ... });
}
```

Para habilitar em outros ambientes, ajuste a condição conforme necessário.

## 📚 Recursos

- [Documentação Oficial Scalar](https://github.com/scalar/scalar)
- [Exemplos de Temas](https://docs.scalar.com/themes)
- [OpenAPI Specification](https://swagger.io/specification/)

## 💡 Dicas

1. **Use tags nos endpoints** para organização:
   ```csharp
   .WithTags("Auth")
   .WithSummary("Realiza login do usuário")
   ```

2. **Adicione descrições** nos DTOs para documentação automática

3. **Use atributos de validação** - eles aparecem na documentação

4. **Teste sempre com tokens válidos** para endpoints protegidos

---

**Aproveite o Scalar para desenvolver e testar sua API! 🚀**
