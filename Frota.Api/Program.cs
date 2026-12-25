using Frota.Api.Endpoints;
using Frota.Api.Handlers;
using Frota.Api.Services;
using Frota.Domain.Models;
using static Frota.Domain.Enums.Perfil;
using Frota.Infra.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using Frota.Domain.Enums;
using Microsoft.OpenApi;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes?.Add("Bearer", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Cole o token JWT gerado no login"
        });

        return Task.CompletedTask;
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddMemoryCache();
builder.Services.AddScoped<TokenService>();

var keyJwt = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Chave JWT não foi configurada.");


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyJwt)),
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                var cache = context.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
                var jti = context.Principal?.FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

                if (jti is not null && cache.TryGetValue($"blacklist:{jti}", out _))
                    context.Fail("Token revogado.");

                return Task.CompletedTask;
            }

        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ApenasGestor", policy =>
        policy.RequireRole(nameof(Perfil.Gestor)))
    .AddPolicy("Operacional", policy =>
        policy.RequireRole(nameof(Perfil.Gestor), nameof(Perfil.OperadorPortaria)));

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();

    if (!await context.Usuarios.AnyAsync())
    {
        var senhaInicial = app.Configuration["Seed:AdminPassword"] ?? "Admin@123";
        var hash = hasher.HashPassword(null!, senhaInicial);

        var admin = new Usuario("Gestor", "Administrado", hash, Gestor);
        context.Usuarios.Add(admin);
        await context.SaveChangesAsync();
    }   
}

app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapGet("/", () => "Hello World!");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapAuthEndpoints();
app.MapViagemEndpoints();
app.MapUsuarioEndpoints();
app.MapMotoristaEndpoints();
app.MapAbastecimentoEndpoints();
app.MapVeiculoEndpoints();
app.Run();