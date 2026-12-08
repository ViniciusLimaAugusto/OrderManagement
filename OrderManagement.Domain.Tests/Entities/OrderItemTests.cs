using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Tests.Entities;

public class OrderItemTests
{
    private static OrderItem CreateOrderItem(Guid? productId, string? productName, decimal unitPrice, int quantity)
    {
        return new OrderItem(productId ?? Guid.Empty, productName ?? "Mechanical Keyboard", unitPrice, quantity);
    }

    [Fact]
    public void Constructor_ShouldCreateValidOrderItem()
    {
        var productId = Guid.NewGuid();
        string productName = "Mechanical Keyboard";
        decimal unitPrice = 150m;
        int quantity = 2;
        decimal subtotal = unitPrice * quantity;
        DateTime beforeCreate = DateTime.UtcNow;

        var orderItem = new OrderItem(productId, productName, unitPrice, quantity);

        DateTime afterCreate = DateTime.UtcNow;

        Assert.Equal(productName, orderItem.ProductName);
        Assert.Equal(unitPrice, orderItem.UnitPrice);
        Assert.Equal(quantity, orderItem.Quantity);
        Assert.Equal(subtotal, orderItem.Subtotal);
        Assert.NotEqual(Guid.Empty, orderItem.Id);
        Assert.InRange(orderItem.CreatedAt, beforeCreate, afterCreate);
        Assert.Equal(DateTimeKind.Utc, orderItem.CreatedAt.Kind);
        Assert.Null(orderItem.UpdatedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateDifferentIds_ForDifferentOrderItems()
    {
        var productId = Guid.NewGuid();

        string productName1 = "Mechanical Keyboard";
        decimal unitPrice1 = 150m;
        int quantity1 = 2;

        string productName2 = "Mechanical Keyboard";
        decimal unitPrice2 = 200m;
        int quantity2 = 1;

        var orderItem1 = CreateOrderItem(productId, productName1, unitPrice1, quantity1);
        var orderItem2 = CreateOrderItem(productId, productName2, unitPrice2, quantity2);

        Assert.NotEqual(orderItem1.Id, orderItem2.Id);
        Assert.Equal(orderItem1.ProductId, orderItem2.ProductId);
    }

    [Theory]
    [InlineData(150, 2, 300)]
    [InlineData(10.50, 3, 31.50)]
    [InlineData(0.01, 1, 0.01)]
    [InlineData(99.99, 10, 999.90)]
    [InlineData(100, 1, 100)]
    public void Subtotal_ShouldReturnCorrectValue(
    decimal unitPrice,
    int quantity,
    decimal expectedSubtotal)
    {
        var productId = Guid.NewGuid();
        string productName = "Mechanical Keyboard";

        var orderItem = CreateOrderItem(productId, productName, unitPrice, quantity);

        Assert.Equal(expectedSubtotal, orderItem.Subtotal);
    }
}
