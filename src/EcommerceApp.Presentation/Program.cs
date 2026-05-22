using BCrypt.Net;
using EcommerceApp.Application.UseCases;
using EcommerceApp.Infrastructure;
using EcommerceApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ─── Fijar ruta absoluta del .db al ContentRoot ───────────────
var dbPath = Path.Combine(builder.Environment.ContentRootPath, "ecommerce.db");
builder.Configuration["ConnectionStrings:DefaultConnection"] = $"Data Source={dbPath}";

// ─── Use Cases (Application Layer) ────────────────────────────
builder.Services.AddScoped<RegisterUseCase>();
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<GetAllProductsUseCase>();
builder.Services.AddScoped<GetProductByIdUseCase>();
builder.Services.AddScoped<CreateProductUseCase>();
builder.Services.AddScoped<UpdateProductUseCase>();
builder.Services.AddScoped<DeleteProductUseCase>();
builder.Services.AddScoped<SearchProductsUseCase>();
builder.Services.AddScoped<GetAllCategoriesUseCase>();
builder.Services.AddScoped<CreateCategoryUseCase>();
builder.Services.AddScoped<CreateOrderUseCase>();

// ─── Infrastructure (EF Core + JWT + Repositorios) ─────────────
builder.Services.AddInfrastructure(builder.Configuration);

// ─── Controllers ───────────────────────────────────────────────
builder.Services.AddControllers();

// ─── Swagger con soporte Bearer JWT ───────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Ecommerce API",
        Version = "v1",
        Description = "API de e-commerce construida con Clean Architecture · Backend 2026"
    });

    // Configurar autenticación JWT en Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresá el token JWT. Ejemplo: Bearer eyJhbGci..."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ─── CORS (para frontend) ─────────────────────────────────────
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// ─── Migrar y sembrar base de datos automáticamente ───────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Seed: usuario admin por defecto
    if (!db.Users.Any(u => u.Email == "admin@ecommerce.com"))
    {
        var admin = new EcommerceApp.Domain.Entities.User(
            "Administrador",
            "admin@ecommerce.com",
            BCrypt.Net.BCrypt.HashPassword("Admin1234!"),
            "Admin"
        );
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

// ─── Middleware Pipeline ───────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ecommerce API v1"));

app.UseCors("AllowAll");
app.UseAuthentication();   // 1ro: ¿quién sos?
app.UseAuthorization();    // 2do: ¿qué podés hacer?
app.MapControllers();

app.Run();
