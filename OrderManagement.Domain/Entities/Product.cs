namespace OrderManagement.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Product(string name, string description, decimal price, int stockQuantity)
    {

        ValidateName(name);

        ValidateDescription(description);

        ValidatePrice(price);

        ValidateStockQuantity(stockQuantity);

        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void ChangeName(string name)
    {
        ValidateName(name);
        if (Name == name)
        {
            return;
        }

        Name = name;
        UpdateTimestamp();
    }

    public void ChangeDescription(string description)
    {
        ValidateDescription(description);
        if (Description == description)
        {
            return;
        }
        Description = description;
        UpdateTimestamp();
    }

    public void ChangePrice(decimal price)
    {
        ValidatePrice(price);
        if (Price == price)
        {
            return;
        }
        Price = price;
        UpdateTimestamp();
    }

    public void AddStock(int quantity)
    {
        ValidateMovementQuantity(quantity);
        StockQuantity = checked(StockQuantity + quantity);
        UpdateTimestamp();
    }

    public void RemoveStock(int quantity)
    {
        ValidateMovementQuantity(quantity);

        if (StockQuantity < quantity)
        {
            throw new InvalidOperationException("Insufficient stock to remove the specified quantity.");
        }

        StockQuantity -= quantity;
        UpdateTimestamp();
    }


    public void Activate()
    {
        if (!IsActive)
        {
            IsActive = true;
            UpdateTimestamp();
        }

    }

    public void Deactivate()
    {

        if (IsActive)
        {
            IsActive = false;
            UpdateTimestamp();
        }

    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name cannot be empty.", nameof(name));
        }
    }

    private static void ValidateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Product description cannot be empty.", nameof(description));
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Product price must be greater than zero.");
        }
    }

    private static void ValidateStockQuantity(int stockQuantity)
    {
        if (stockQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stockQuantity), "Product stock quantity cannot be negative.");
        }
    }

    private static void ValidateMovementQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Remove Stock quantity cannot be zero or negative.");
        }
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
