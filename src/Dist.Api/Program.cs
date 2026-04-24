using System.Text;
using Dist.Api.Features.Auth;
using Dist.Api.Features.Products;
using Dist.Api.Infrastructure.Context;
using Dist.Api.Infrastructure.Errors;
using Dist.Api.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configuração do OpenAPI (Swagger no .NET 9/10)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "API Distribuidora";
        document.Info.Version = "v1";
        document.Info.Description = "API para gerenciamento de distribuidora";
        return Task.CompletedTask;
    });
});

// 1. Banco de Dados (In-Memory)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("DistribuidoraDb"));

// 2. Segurança (Argon2id + Pepper)
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

// 3. Tratamento Global de Erros
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// 3.1 CORS
const string corsPolicyName = "Frontend";
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsPolicyName, policy =>
    {
        if (allowedOrigins is { Length: > 0 })
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
            return;
        }

        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 4. Autenticação e Autorização
builder.Services.AddScoped<ITokenService, TokenService>();

var jwtKey = Environment.GetEnvironmentVariable("AUTH__JWTKEY")
             ?? builder.Configuration["Auth:JwtKey"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException("JWT signing key is not configured. Set AUTH__JWTKEY or Auth:JwtKey.");
}

var jwtIssuer = builder.Configuration["Auth:Issuer"] ?? "Dist.Api";
var jwtAudience = builder.Configuration["Auth:Audience"] ?? "Dist.Api.Client";
var key = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = "Bearer";
    x.DefaultChallengeScheme = "Bearer";
}).AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();

// Configurações de Desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("API Distribuidora")
            .WithTheme(ScalarTheme.DeepSpace)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors(corsPolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => "API Distribuidora Rodando!")
    .WithName("HealthCheck")
    .WithTags("Health")
    .WithSummary("Verifica se a API está funcionando")
    .ExcludeFromDescription();

Login.MapEndpoint(app);
GetProducts.MapEndpoint(app);

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    var hasher = services.GetRequiredService<IPasswordHasher>();
    SeedData.Initialize(context, hasher);
}

app.Run();