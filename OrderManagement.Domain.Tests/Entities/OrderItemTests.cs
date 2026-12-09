using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Tests.Entities;

public class OrderItemTests
{
    private static OrderItem CreateOrderItem(Guid? productId = null, string? productName = "Mechanical Keyboard", decimal unitPrice = 150m, int quantity = 2)
    {
        return new OrderItem(productId ?? Guid.NewGuid(), productName!, unitPrice, quantity);
    }

    private static Product CreateProduct(
    string name = "Mechanical Keyboard",
    string description = "Mechanical Keyboard Description",
    decimal price = 150m,
    int stockQuantity = 10)
    {
        return new Product(name, description, price, stockQuantity);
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

    [Fact]
    public void Constructor_ShouldNotChangeProductStock()
    {
        var product = CreateProduct();
        var orderItem = CreateOrderItem(productId: product.Id, productName: product.Name, unitPrice: product.Price, quantity: 3);

        Assert.Equal(3, orderItem.Quantity);
        Assert.Equal(10, product.StockQuantity);
        Assert.Null(product.UpdatedAt);
    }

    [Fact]
    public void UnitPrice_ShouldRemainUnchanged_WhenProductPriceChanges()
    {
        var product = CreateProduct();
        var orderItem = CreateOrderItem(productId: product.Id, productName: product.Name, unitPrice: product.Price);

        product.ChangePrice(200m);

        Assert.Equal(200m, product.Price);
        Assert.Equal(150m, orderItem.UnitPrice);
        Assert.Equal(300m, orderItem.Subtotal);
        Assert.Null(orderItem.UpdatedAt);
    }

    [Fact]
    public void ProductName_ShouldRemainUnchanged_WhenProductNameChanges()
    {
        var product = CreateProduct();
        var orderItem = CreateOrderItem(productId: product.Id, productName: product.Name, unitPrice: product.Price);

        product.ChangeName("Gaming Keyboard");

        Assert.Equal("Gaming Keyboard", product.Name);
        Assert.Equal("Mechanical Keyboard", orderItem.ProductName);
        Assert.Equal(product.Id, orderItem.ProductId);
        Assert.Null(orderItem.UpdatedAt);
    }

    [Theory]
    [InlineData(1, 150)]
    [InlineData(3, 450)]
    [InlineData(5, 750)]
    [InlineData(10, 1500)]
    public void ChangeQuantity_ShouldUpdateQuantityAndSubtotal_WhenQuantityIsValid(int quantity, decimal expectedSubtotal)
    {
        var orderItem = CreateOrderItem();
        DateTime beforeChange = DateTime.UtcNow;

        orderItem.ChangeQuantity(quantity);

        DateTime afterChange = DateTime.UtcNow;

        Assert.Equal(quantity, orderItem.Quantity);
        Assert.Equal(expectedSubtotal, orderItem.Subtotal);
        Assert.NotNull(orderItem.UpdatedAt);
        Assert.InRange(orderItem.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, orderItem.UpdatedAt.Value.Kind);
    }

    [Fact]
    public void ChangeQuantity_ShouldPreserveOtherProperties()
    {
        var orderItem = CreateOrderItem(quantity: 2);
        Guid originalId = orderItem.Id;
        Guid originalProductId = orderItem.ProductId;
        string originalProductName = orderItem.ProductName;
        decimal originalUnitPrice = orderItem.UnitPrice;
        DateTime originalCreate = orderItem.CreatedAt;

        orderItem.ChangeQuantity(3);

        Assert.Equal(originalId, orderItem.Id);
        Assert.Equal(originalProductId, orderItem.ProductId);
        Assert.Equal(originalProductName, orderItem.ProductName);
        Assert.Equal(originalUnitPrice, orderItem.UnitPrice);
        Assert.Equal(originalCreate, orderItem.CreatedAt);
        Assert.Equal(3, orderItem.Quantity);
        Assert.Equal(450m, orderItem.Subtotal);
        Assert.NotNull(orderItem.UpdatedAt);
    }

    [Fact]
    public void ChangeQuantity_ShouldAcceptIntMaxValue_WhenSubtotalDoesNotOverflow()
    {
        decimal unitPrice = 1m;
        int quantity = 1;
        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: quantity);

        orderItem.ChangeQuantity(int.MaxValue);

        Assert.Equal(int.MaxValue, orderItem.Quantity);
        Assert.Equal(2147483647m, orderItem.Subtotal);
        Assert.NotNull(orderItem.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(int.MinValue)]
    public void ChangeQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsInvalid(int quantity)
    {
        var orderItem = CreateOrderItem(quantity: 2);

        int originalQuantity = orderItem.Quantity;
        decimal originalSubtotal = orderItem.Subtotal;
        DateTime? originalUpdatedAt = orderItem.UpdatedAt;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => orderItem.ChangeQuantity(quantity));

        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(originalQuantity, orderItem.Quantity);
        Assert.Equal(originalSubtotal, orderItem.Subtotal);
        Assert.Equal(originalUpdatedAt, orderItem.UpdatedAt);
    }

    [Fact]
    public void ChangeQuantity_ShouldThrowOverflowException_WhenSubtotalExceedsDecimalMaxValue()
    {
        decimal unitPrice = decimal.MaxValue;
        int quantity = 1;

        var orderItem = CreateOrderItem(quantity: quantity, unitPrice: unitPrice);

        Assert.Throws<OverflowException>(() => orderItem.ChangeQuantity(2));
    }

    [Fact]
    public void ChangeQuantity_ShouldPreserveState_WhenSubtotalOverflows()
    {
        decimal unitPrice = decimal.MaxValue;
        int quantity = 1;

        var orderItem = CreateOrderItem(quantity: quantity, unitPrice: unitPrice);

        Assert.Throws<OverflowException>(() => orderItem.ChangeQuantity(2));
        Assert.Equal(unitPrice, orderItem.UnitPrice);
        Assert.Equal(quantity, orderItem.Quantity);
        Assert.Equal(decimal.MaxValue, orderItem.Subtotal);
        Assert.Null(orderItem.UpdatedAt);
    }

    [Fact]
    public void ChangeQuantity_ShouldPreserveUpdatedAt_WhenInvalidQuantityIsProvidedAfterPreviousChange()
    {
        var orderItem = CreateOrderItem(quantity: 2);

        orderItem.ChangeQuantity(3);

        Assert.NotNull(orderItem.UpdatedAt);

        DateTime? updateTimeBeforeInvalidChange = orderItem.UpdatedAt;

        Assert.Throws<ArgumentOutOfRangeException>(() => orderItem.ChangeQuantity(-1));
        Assert.Equal(3, orderItem.Quantity);
        Assert.Equal(450m, orderItem.Subtotal);
        Assert.Equal(updateTimeBeforeInvalidChange, orderItem.UpdatedAt);
    }

    [Fact]
    public void ChangeQuantity_ShouldPreserveState_WhenSubtotalOverflowsAfterPreviousChange()
    {
        decimal unitPrice = decimal.MaxValue / 4m;
        int initialQuantity = 1;

        var orderItem = CreateOrderItem(unitPrice: unitPrice, quantity: initialQuantity);

        orderItem.ChangeQuantity(2);

        Assert.Equal(2, orderItem.Quantity);
        Assert.NotNull(orderItem.UpdatedAt);

        int quantityAfterChange = orderItem.Quantity;
        decimal unitPriceAfterChange = orderItem.UnitPrice;
        DateTime? updatedAtAfterChange = orderItem.UpdatedAt;
        decimal subtotalAfterChange = orderItem.Subtotal;

        Assert.Throws<OverflowException>(() => orderItem.ChangeQuantity(5));
        Assert.Equal(quantityAfterChange, orderItem.Quantity);
        Assert.Equal(unitPriceAfterChange, orderItem.UnitPrice);
        Assert.Equal(updatedAtAfterChange, orderItem.UpdatedAt);
        Assert.Equal(subtotalAfterChange, orderItem.Subtotal);
    }

    [Fact]
    public void ChangeQuantity_ShouldNotUpdateOrderItem_WhenQuantityIsUnchanged()
    {
        var orderItem = CreateOrderItem(quantity: 2);
        int originalQuantity = orderItem.Quantity;
        decimal originalSubtotal = orderItem.Subtotal;
        DateTime? originalUpdatedAt = orderItem.UpdatedAt;

        orderItem.ChangeQuantity(2);

        Assert.Equal(originalQuantity, orderItem.Quantity);
        Assert.Equal(originalSubtotal, orderItem.Subtotal);
        Assert.Equal(originalUpdatedAt, orderItem.UpdatedAt);
    }

    [Fact]
    public void ChangeQuantity_ShouldPreserveUpdatedAt_WhenQuantityIsUnchangedAfterPreviousChange()
    {
        var orderItem = CreateOrderItem();

        orderItem.ChangeQuantity(3);

        Assert.NotNull(orderItem.UpdatedAt);

        DateTime? originalUpdatedAt = orderItem.UpdatedAt;

        orderItem.ChangeQuantity(3);

        Assert.Equal(3, orderItem.Quantity);
        Assert.Equal(450m, orderItem.Subtotal);
        Assert.Equal(originalUpdatedAt, orderItem.UpdatedAt);
    }
}
