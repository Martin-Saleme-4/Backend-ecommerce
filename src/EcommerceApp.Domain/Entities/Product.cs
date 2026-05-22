namespace EcommerceApp.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public bool IsActive { get; private set; }
    public Guid CategoryId { get; private set; }

    // Navigation
    public Category? Category { get; private set; }

    private Product() { }

    public Product(string name, string description, decimal price, int stock, Guid categoryId)
    {
        if (price <= 0) throw new ArgumentException("El precio debe ser mayor a cero.");
        if (stock < 0) throw new ArgumentException("El stock no puede ser negativo.");

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
        IsActive = true;
    }

    public void Update(string name, string description, decimal price, Guid categoryId)
    {
        if (price <= 0) throw new ArgumentException("El precio debe ser mayor a cero.");
        Name = name;
        Description = description;
        Price = price;
        CategoryId = categoryId;
    }

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
        if (Stock < quantity)
            throw new InvalidOperationException($"Stock insuficiente. Disponible: {Stock}, solicitado: {quantity}.");
        Stock -= quantity;
    }

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("La cantidad debe ser positiva.");
        Stock += quantity;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}
