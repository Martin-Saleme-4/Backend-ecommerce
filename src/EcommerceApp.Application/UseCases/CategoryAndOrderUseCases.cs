using EcommerceApp.Application.DTOs;
using EcommerceApp.Application.Interfaces;
using EcommerceApp.Domain.Entities;

namespace EcommerceApp.Application.UseCases;

// ─── Category Use Cases ────────────────────────────────────────

public class GetAllCategoriesUseCase
{
    private readonly ICategoryRepository _repo;
    public GetAllCategoriesUseCase(ICategoryRepository repo) => _repo = repo;

    public async Task<IEnumerable<CategoryDto>> Execute(CancellationToken ct = default)
    {
        var cats = await _repo.GetAllAsync(ct);
        return cats.Select(c => new CategoryDto(c.Id, c.Name));
    }
}

public class CreateCategoryUseCase
{
    private readonly ICategoryRepository _repo;
    public CreateCategoryUseCase(ICategoryRepository repo) => _repo = repo;

    public async Task<CategoryDto> Execute(CreateCategoryRequest req, CancellationToken ct = default)
    {
        var category = new Category(req.Name);
        await _repo.AddAsync(category, ct);
        return new CategoryDto(category.Id, category.Name);
    }
}

// ─── Order Use Cases ───────────────────────────────────────────

public class CreateOrderUseCase
{
    private readonly IOrderRepository _orderRepo;
    private readonly IProductRepository _productRepo;

    public CreateOrderUseCase(IOrderRepository orderRepo, IProductRepository productRepo)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
    }

    public async Task<OrderDto> Execute(Guid userId, CreateOrderRequest req, CancellationToken ct = default)
    {
        var order = new Order(userId);

        foreach (var item in req.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId, ct)
                ?? throw new KeyNotFoundException($"Producto con id {item.ProductId} no encontrado.");

            product.ReduceStock(item.Quantity);  // regla de negocio en la entidad
            await _productRepo.UpdateAsync(product, ct);
            order.AddItem(product, item.Quantity);
        }

        order.Confirm();
        await _orderRepo.AddAsync(order, ct);

        return MapToDto(order);
    }

    public async Task<IEnumerable<OrderDto>> GetByUser(Guid userId, CancellationToken ct = default)
    {
        var orders = await _orderRepo.GetByUserIdAsync(userId, ct);
        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetById(Guid id, CancellationToken ct = default)
    {
        var order = await _orderRepo.GetByIdWithItemsAsync(id, ct);
        return order is null ? null : MapToDto(order);
    }

    private static OrderDto MapToDto(Order order) => new(
        order.Id,
        order.UserId,
        order.CreatedAt,
        order.Status.ToString(),
        order.Total,
        order.Items.Select(i => new OrderItemDto(
            i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.UnitPrice * i.Quantity
        )).ToList()
    );
}
