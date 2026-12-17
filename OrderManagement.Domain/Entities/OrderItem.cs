namespace OrderManagement.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; }
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal Subtotal => UnitPrice * Quantity;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    internal OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        ValidateProductId(productId);
        ValidateUnitPrice(unitPrice);
        ValidateQuantity(quantity);
        _ = unitPrice * quantity;

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = ValidateAndNormalizeProductName(productName);
        UnitPrice = unitPrice;
        Quantity = quantity;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    private static void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
        }
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be a positive integer.");
        }
    }
    private static void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price must be greater than zero.");
        }
    }

    private static string ValidateAndNormalizeProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name cannot be null or empty.", nameof(productName));
        }

        return productName.Trim();
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    internal void ChangeQuantity(int quantity)
    {
        ValidateQuantity(quantity);

        if (Quantity == quantity)
        {
            return;
        }

        _ = UnitPrice * quantity;

        Quantity = quantity;
        UpdateTimestamp();
    }
}

