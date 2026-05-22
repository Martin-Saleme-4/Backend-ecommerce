using EcommerceApp.Domain.Enums;

namespace EcommerceApp.Application.DTOs;

// ─── Auth ─────────────────────────────────────────────────────
public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, string Name, string Email, string Role);

// ─── Products ─────────────────────────────────────────────────
public record CreateProductRequest(string Name, string Description, decimal Price, int Stock, Guid CategoryId);
public record UpdateProductRequest(string Name, string Description, decimal Price, Guid CategoryId);

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsActive,
    Guid CategoryId,
    string CategoryName);

// ─── Categories ───────────────────────────────────────────────
public record CreateCategoryRequest(string Name);
public record CategoryDto(Guid Id, string Name);

// ─── Orders ───────────────────────────────────────────────────
public record CreateOrderRequest(List<OrderItemRequest> Items);
public record OrderItemRequest(Guid ProductId, int Quantity);

public record OrderDto(
    Guid Id,
    Guid UserId,
    DateTime CreatedAt,
    string Status,
    decimal Total,
    List<OrderItemDto> Items);

public record OrderItemDto(
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal Subtotal);
