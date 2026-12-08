using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Tests.Entities;

public class OrderItemTests
{
    private static OrderItem CreateOrderItem(Guid? productId = null, string? productName = "Mechanical Keyboard", decimal unitPrice = 150m, int quantity = 2)
    {
        return new OrderItem(productId ?? Guid.NewGuid(), productName!, unitPrice, quantity);
    }

    [Fact]
    public void Constructor_ShouldCreateValidOrderItem()
    {
        var productId = Guid.NewGuid();
        string productName = "Mechanical Keyboard";
        decimal unitPrice = 150m;
        int quantity = 2;
        decimal subtotal = 300m;
        DateTime beforeCreate = DateTime.UtcNow;

        var orderItem = new OrderItem(productId, productName, unitPrice, quantity);

        DateTime afterCreate = DateTime.UtcNow;

        Assert.Equal(productId, orderItem.ProductId);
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

        var orderItem1 = CreateOrderItem(productId);
        var orderItem2 = CreateOrderItem(productId);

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
        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: quantity);

        Assert.Equal(expectedSubtotal, orderItem.Subtotal);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentException_WhenProductIdIsEmpty()
    {
        var productId = Guid.Empty;

        var exception = Assert.Throws<ArgumentException>(() => CreateOrderItem(productId: productId));

        Assert.Equal("productId", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_ShouldThrowArgumentException_WhenProductNameIsInvalid(string? productName)
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateOrderItem(productName: productName));

        Assert.Equal("productName", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    [InlineData(-150)]

    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenUnitPriceIsInvalid(decimal unitPrice)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => CreateOrderItem(unitPrice: unitPrice));

        Assert.Equal("unitPrice", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(int.MinValue)]
    public void Constructor_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsInvalid(int quantity)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => CreateOrderItem(quantity: quantity));

        Assert.Equal("quantity", exception.ParamName);
    }

    [Theory]
    [InlineData("  Mechanical Keyboard")]
    [InlineData("Mechanical Keyboard  ")]
    [InlineData("  Mechanical Keyboard  ")]
    [InlineData("Mechanical Keyboard")]
    public void Constructor_ShouldTrimProductName(string productName)
    {
        var orderItem = CreateOrderItem(productName: productName);

        Assert.Equal("Mechanical Keyboard", orderItem.ProductName);
    }

    [Fact]
    public void Constructor_ShouldCreateOrderItem_WhenUnitPriceIsDecimalMaxValue()
    {
        decimal unitPrice = decimal.MaxValue;
        int quantity = 1;
        decimal subtotal = decimal.MaxValue;

        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: quantity);

        Assert.Equal(unitPrice, orderItem.UnitPrice);
        Assert.Equal(quantity, orderItem.Quantity);
        Assert.Equal(subtotal, orderItem.Subtotal);
    }

    [Fact]
    public void Constructor_ShouldCreateOrderItem_WhenQuantityIsIntMaxValue()
    {
        decimal unitPrice = 1m;
        int quantity = int.MaxValue;
        decimal subtotal = 2147483647m;

        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: quantity);

        Assert.Equal(unitPrice, orderItem.UnitPrice);
        Assert.Equal(quantity, orderItem.Quantity);
        Assert.Equal(subtotal, orderItem.Subtotal);
    }

    [Fact]
    public void Constructor_ShouldCreateOrderItem_WhenUnitPriceIsSmallestPositiveDecimal()
    {
        decimal unitPrice = 0.0000000000000000000000000001m;
        int quantity = 1;
        decimal subtotal = 0.0000000000000000000000000001m;

        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: quantity);

        Assert.Equal(unitPrice, orderItem.UnitPrice);
        Assert.Equal(subtotal, orderItem.Subtotal);
    }

    [Fact]
    public void Constructor_ShouldThrowOverflowException_WhenSubtotalExceedsDecimalMaxValue()
    {
        decimal unitPrice = decimal.MaxValue;
        int quantity = 2;

        Assert.Throws<OverflowException>(() => CreateOrderItem(unitPrice: unitPrice, quantity: quantity));
    }
}
