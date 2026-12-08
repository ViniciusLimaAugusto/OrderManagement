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
    public DateTime? UpdateAt { get; private set; }

    public OrderItem(Guid productId, string productName, decimal unitPrice, int quantity)
    {
        ValidateProductId(productId);
        ValidateAndNormalizeProductName(productName);
        ValidateUnitPrice(unitPrice);
        ValidateQuantity(quantity);
        ValidateSubtotal(unitPrice, quantity);

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        CreatedAt = DateTime.UtcNow;
        UpdateAt = null;
    }

    private void ValidateProductId(Guid productId)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("ProductId cannot be empty.", nameof(productId));
        }
    }

    private void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }
    }
    private void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price must be greater than zero.");
        }
    }

    private void ValidateAndNormalizeProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name cannot be null or empty.", nameof(productName));
        }

        productName = productName.Trim();
    }

    private void ValidateSubtotal(decimal unitPrice, int quantity)
    {
        if (unitPrice * quantity >= decimal.MaxValue)
        {
            throw new OverflowException("Subtotal must be less than the maximum value for decimal.");
        }
    }

    private void UpdateTimestamp()
    {
        UpdateAt = DateTime.UtcNow;
    }

    public void ChangeQuantity(int quantity)
    {
        ValidateQuantity(quantity);
        if (Quantity != quantity)
        {
            Quantity = quantity;
            UpdateTimestamp();
        }
    }
}

