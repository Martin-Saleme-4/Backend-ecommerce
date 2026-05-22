using EcommerceApp.Application.DTOs;
using EcommerceApp.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly GetAllProductsUseCase _getAll;
    private readonly GetProductByIdUseCase _getById;
    private readonly CreateProductUseCase _create;
    private readonly UpdateProductUseCase _update;
    private readonly DeleteProductUseCase _delete;
    private readonly SearchProductsUseCase _search;

    public ProductsController(
        GetAllProductsUseCase getAll,
        GetProductByIdUseCase getById,
        CreateProductUseCase create,
        UpdateProductUseCase update,
        DeleteProductUseCase delete,
        SearchProductsUseCase search)
    {
        _getAll = getAll;
        _getById = getById;
        _create = create;
        _update = update;
        _delete = delete;
        _search = search;
    }

    /// <summary>Obtiene todos los productos activos (público)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _getAll.Execute(ct));

    /// <summary>Busca productos por nombre (público)</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string term, CancellationToken ct)
        => Ok(await _search.Execute(term, ct));

    /// <summary>Obtiene un producto por ID (público)</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var product = await _getById.Execute(id, ct);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>Crea un nuevo producto (solo Admin)</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        try
        {
            var result = await _create.Execute(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Actualiza un producto (solo Admin)</summary>
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        try
        {
            await _update.Execute(id, request, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>Elimina un producto (solo Admin)</summary>
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            await _delete.Execute(id, ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
