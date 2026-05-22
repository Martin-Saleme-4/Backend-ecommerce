using System.Security.Claims;
using EcommerceApp.Application.DTOs;
using EcommerceApp.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApp.Presentation.Controllers;

// ─── CategoriesController ──────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly GetAllCategoriesUseCase _getAll;
    private readonly CreateCategoryUseCase _create;

    public CategoriesController(GetAllCategoriesUseCase getAll, CreateCategoryUseCase create)
    {
        _getAll = getAll;
        _create = create;
    }

    /// <summary>Lista todas las categorías (público)</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _getAll.Execute(ct));

    /// <summary>Crea una categoría (solo Admin)</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var result = await _create.Execute(request, ct);
        return CreatedAtAction(nameof(GetAll), result);
    }
}

// ─── OrdersController ──────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Authorize]   // todos los endpoints de pedidos requieren estar autenticado
public class OrdersController : ControllerBase
{
    private readonly CreateOrderUseCase _orderUseCase;

    public OrdersController(CreateOrderUseCase orderUseCase)
        => _orderUseCase = orderUseCase;

    /// <summary>Obtiene los pedidos del usuario autenticado</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyOrders(CancellationToken ct)
    {
        var userId = GetUserId();
        var orders = await _orderUseCase.GetByUser(userId, ct);
        return Ok(orders);
    }

    /// <summary>Obtiene un pedido por ID (solo el dueño)</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await _orderUseCase.GetById(id, ct);
        if (order is null) return NotFound();

        // Solo el dueño o un Admin puede ver el pedido
        var userId = GetUserId();
        if (order.UserId != userId && !User.IsInRole("Admin"))
            return Forbid();

        return Ok(order);
    }

    /// <summary>Crea un nuevo pedido para el usuario autenticado</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        try
        {
            var userId = GetUserId();
            var result = await _orderUseCase.Execute(userId, request, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private Guid GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException("Token inválido.");
        return Guid.Parse(claim);
    }
}
