using EcommerceApp.Application.DTOs;
using EcommerceApp.Application.Interfaces;
using EcommerceApp.Domain.Entities;

namespace EcommerceApp.Application.UseCases;

public class GetAllProductsUseCase
{
    private readonly IProductRepository _repo;
    public GetAllProductsUseCase(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductDto>> Execute(CancellationToken ct = default)
    {
        var products = await _repo.GetAllAsync(ct);
        return products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.Stock, p.IsActive,
            p.CategoryId, p.Category?.Name ?? ""));
    }
}

public class GetProductByIdUseCase
{
    private readonly IProductRepository _repo;
    public GetProductByIdUseCase(IProductRepository repo) => _repo = repo;

    public async Task<ProductDto?> Execute(Guid id, CancellationToken ct = default)
    {
        var p = await _repo.GetByIdAsync(id, ct);
        if (p is null) return null;
        return new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Stock, p.IsActive,
            p.CategoryId, p.Category?.Name ?? "");
    }
}

public class CreateProductUseCase
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public CreateProductUseCase(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public async Task<ProductDto> Execute(CreateProductRequest req, CancellationToken ct = default)
    {
        var category = await _categoryRepo.GetByIdAsync(req.CategoryId, ct)
            ?? throw new InvalidOperationException("La categoría no existe.");

        var product = new Product(req.Name, req.Description, req.Price, req.Stock, req.CategoryId);
        await _productRepo.AddAsync(product, ct);

        return new ProductDto(product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.IsActive, product.CategoryId, category.Name);
    }
}

public class UpdateProductUseCase
{
    private readonly IProductRepository _repo;
    public UpdateProductUseCase(IProductRepository repo) => _repo = repo;

    public async Task Execute(Guid id, UpdateProductRequest req, CancellationToken ct = default)
    {
        var product = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto con id {id} no encontrado.");
        product.Update(req.Name, req.Description, req.Price, req.CategoryId);
        await _repo.UpdateAsync(product, ct);
    }
}

public class DeleteProductUseCase
{
    private readonly IProductRepository _repo;
    public DeleteProductUseCase(IProductRepository repo) => _repo = repo;

    public async Task Execute(Guid id, CancellationToken ct = default)
    {
        var product = await _repo.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException($"Producto con id {id} no encontrado.");
        await _repo.DeleteAsync(id, ct);
    }
}

public class SearchProductsUseCase
{
    private readonly IProductRepository _repo;
    public SearchProductsUseCase(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductDto>> Execute(string term, CancellationToken ct = default)
    {
        var products = await _repo.SearchByNameAsync(term, ct);
        return products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.Stock, p.IsActive,
            p.CategoryId, p.Category?.Name ?? ""));
    }
}
