using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Tests.Entities;

public class OrderTests
{
    private static Customer CreateCustomer(string? name = "John Doe", string? email = "john.doe@example.com", string? phone = null)
    {
        return new Customer(name!, email!, phone);
    }

    private static Order CreateOrder(Customer? customer)
    {
        return new Order(customer!);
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
    public void Constructor_ShouldCreateValidOrder()
    {
        var customer = CreateCustomer();

        DateTime beforeOrderCreate = DateTime.UtcNow;

        var order = CreateOrder(customer);

        DateTime afterOrderCreate = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(customer.Id, order.CustomerId);
        Assert.Equal(customer.Name, order.CustomerName);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.InRange(order.CreatedAt, beforeOrderCreate, afterOrderCreate);
        Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void Constructor_ShouldGenerateDifferentIds_ForDifferentOrders()
    {
        var customer = CreateCustomer();

        var order1 = CreateOrder(customer);
        var order2 = CreateOrder(customer);

        Assert.NotEqual(order1.Id, order2.Id);
        Assert.Equal(customer.Id, order1.CustomerId);
        Assert.Equal(customer.Id, order2.CustomerId);
    }

    [Fact]
    public void Constructor_ShouldThrowArgumentNullException_WhenCustomerIsNull()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => CreateOrder(null));
        Assert.Equal("customer", exception.ParamName);
    }

    [Fact]
    public void Constructor_ShouldThrowInvalidOperationException_WhenCustomerIsInactive()
    {
        var customer = CreateCustomer();
        customer.Deactivate();

        Assert.Throws<InvalidOperationException>(() => CreateOrder(customer));
    }

    [Fact]
    public void CustomerName_ShouldRemainUnchanged_WhenCustomerNameChanges()
    {
        var customer = CreateCustomer();
        string originalName = customer.Name;

        var order = CreateOrder(customer);
        customer.ChangeName("Jane Doe");

        Assert.Equal("Jane Doe", customer.Name);
        Assert.Equal(originalName, order.CustomerName);
        Assert.Equal(customer.Id, order.CustomerId);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void Constructor_ShouldInitializeItemsAsEmpty()
    {
        var customer = CreateCustomer();

        var order = CreateOrder(customer);

        Assert.Empty(order.Items);
    }

    [Fact]
    public void Constructor_ShouldInitializeTotalAsZero()
    {
        var customer = CreateCustomer();

        var order = CreateOrder(customer);

        Assert.Equal(0m, order.Total);
    }

    [Fact]
    public void Items_ShouldPreventExternalModification()
    {
        var customer = CreateCustomer();

        var order = CreateOrder(customer);

        var orderItem = new OrderItem(Guid.NewGuid(), "Mechanical Keyboard", 100m, 2);

        var collection = (ICollection<OrderItem>)order.Items;

        Assert.Throws<NotSupportedException>(() => collection.Add(orderItem));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldAddItem_WhenProductIsValid()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var orderItem = Assert.Single(order.Items);

        Assert.NotEqual(Guid.Empty, orderItem.Id);
        Assert.Equal(product.Id, orderItem.ProductId);
        Assert.Equal(product.Name, orderItem.ProductName);
        Assert.Equal(130m, orderItem.UnitPrice);
        Assert.Equal(2, orderItem.Quantity);
        Assert.Equal(260m, orderItem.Subtotal);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void AddItem_ShouldUpdateTotal_WhenItemIsAdded()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        Assert.Equal(260m, order.Total);
    }

    [Fact]
    public void AddItem_ShouldAddMultipleItems_AndCalculateTotal()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);
        var monitor = CreateProduct("Monitor", "Monitor Description", 900m, 1);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);
        order.AddItem(monitor, 900m, 1);

        Assert.Equal(3, order.Items.Count);
        Assert.Contains(order.Items, item => item.ProductId == keyboard.Id);
        Assert.Contains(order.Items, item => item.ProductId == mouse.Id);
        Assert.Contains(order.Items, item => item.ProductId == monitor.Id);
        Assert.Equal(1400m, order.Total);
    }

    [Fact]
    public void AddItem_ShouldUpdateTimestamp_WhenItemIsAdded()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        DateTime beforeAdd = DateTime.UtcNow;

        order.AddItem(product, 130m, 2);

        DateTime afterAdd = DateTime.UtcNow;

        Assert.NotNull(order.UpdatedAt);
        Assert.InRange(order.UpdatedAt.Value, beforeAdd, afterAdd);
        Assert.Equal(DateTimeKind.Utc, order.UpdatedAt.Value.Kind);
    }

    [Fact]
    public void AddItem_ShouldPreserveOtherProperties_WhenItemIsAdded()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        Guid originalId = order.Id;
        Guid originalCustomerId = order.CustomerId;
        string originalCustomerName = order.CustomerName;
        OrderStatus originalStatus = order.Status;
        DateTime originalCreatedAt = order.CreatedAt;

        order.AddItem(product, 130m, 2);

        Assert.Equal(originalId, order.Id);
        Assert.Equal(originalCustomerId, order.CustomerId);
        Assert.Equal(originalCustomerName, order.CustomerName);
        Assert.Equal(originalStatus, order.Status);
        Assert.Equal(originalCreatedAt, order.CreatedAt);
        Assert.Single(order.Items);
    }

    [Fact]
    public void AddItem_ShouldThrowArgumentNullException_WhenProductIsNull()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);

        var exception = Assert.Throws<ArgumentNullException>(() => order.AddItem(null!, 130m, 2));

        Assert.Equal("product", exception.ParamName);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldThrowInvalidOperationException_WhenProductIsInactive()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        product.Deactivate();

        Assert.Throws<InvalidOperationException>(() => order.AddItem(product, 130m, 2));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    [InlineData(-150)]
    public void AddItem_ShouldThrowArgumentOutOfRangeException_WhenUnitPriceIsInvalid(decimal unitPrice)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(product, unitPrice, 2));

        Assert.Equal("unitPrice", exception.ParamName);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(int.MinValue)]
    public void AddItem_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsInvalid(int quantity)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(product, 130m, quantity));

        Assert.Equal("quantity", exception.ParamName);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldPreserveProductName_WhenProductNameChanges()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var originalName = product.Name;
        DateTime? originalUpdated = order.UpdatedAt;

        product.ChangeName("Mechanical Keyboard Pro");

        var item = Assert.Single(order.Items);

        Assert.Equal("Mechanical Keyboard Pro", product.Name);
        Assert.Equal(originalName, item.ProductName);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldPreserveUnitPrice_WhenProductPriceChanges()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        DateTime? originalUpdated = order.UpdatedAt;

        product.ChangePrice(250m);

        var item = Assert.Single(order.Items);

        Assert.Equal(250m, product.Price);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(260m, item.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldPreserveExistingItem_WhenProductIsDeactivated()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var originalItem = Assert.Single(order.Items);

        Guid originalId = originalItem.Id;
        DateTime? originalUpdated = order.UpdatedAt;

        product.Deactivate();

        var item = Assert.Single(order.Items);

        Assert.False(product.IsActive);
        Assert.Equal(originalId, item.Id);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(product.Name, item.ProductName);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(260m, item.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldCreateSeparateItems_WhenSameProductIsAddedTwice()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);
        order.AddItem(product, 130m, 2);

        Assert.Equal(2, order.Items.Count);
        Assert.Distinct(order.Items.Select(item => item.Id));
        Assert.All(order.Items, item =>
        {
            Assert.NotEqual(Guid.Empty, item.Id);
            Assert.Equal(product.Id, item.ProductId);
            Assert.Equal(product.Name, item.ProductName);
            Assert.Equal(130m, item.UnitPrice);
            Assert.Equal(2, item.Quantity);
            Assert.Equal(260m, item.Subtotal);
        });
        Assert.Equal(520m, order.Total);
    }

    [Fact]
    public void AddItem_ShouldPreserveIndividualValues_WhenSameProductIsAddedWithDifferentPrices()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var originalItem = Assert.Single(order.Items);
        Guid originalId = originalItem.Id;

        order.AddItem(product, 100m, 3);

        var item1 = order.Items.Single(item => item.Id == originalId);
        var item2 = order.Items.Single(item => item.Id != originalId);

        Assert.Equal(2, order.Items.Count);
        Assert.All(order.Items, item => Assert.Equal(product.Id, item.ProductId));
        Assert.Distinct(order.Items.Select(item => item.Id));
        Assert.Equal(originalId, item1.Id);
        Assert.Equal(130m, item1.UnitPrice);
        Assert.Equal(2, item1.Quantity);
        Assert.Equal(260m, item1.Subtotal);
        Assert.Equal(100m, item2.UnitPrice);
        Assert.Equal(3, item2.Quantity);
        Assert.Equal(300m, item2.Subtotal);
        Assert.Equal(560m, order.Total);
    }

    [Fact]
    public void AddItem_ShouldThrowOverflowException_WhenItemSubtotalOverflows()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        Assert.Throws<OverflowException>(() => order.AddItem(product, decimal.MaxValue, 2));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void AddItem_ShouldThrowOverflowException_WhenOrderTotalOverflows()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product1 = CreateProduct();
        var product2 = CreateProduct("Product test", "Product test description");

        order.AddItem(product1, decimal.MaxValue, 1);

        var originalItem = order.Items.Single();
        Guid originalId = originalItem.Id;
        DateTime? originalUpdated = order.UpdatedAt;

        Assert.Throws<OverflowException>(() => order.AddItem(product2, 1m, 1));

        var item = Assert.Single(order.Items);

        Assert.Equal(originalId, item.Id);
        Assert.Equal(product1.Id, item.ProductId);
        Assert.Equal(decimal.MaxValue, item.UnitPrice);
        Assert.Equal(1, item.Quantity);
        Assert.Equal(decimal.MaxValue, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void AddItem_ShouldAllowItem_WhenTotalReachesDecimalMaxValue()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        var product2 = CreateProduct("Product test", "Product test description");

        order.AddItem(product, decimal.MaxValue - 1m, 1);
        order.AddItem(product2, 1m, 1);

        Assert.Equal(2, order.Items.Count);
        Assert.Contains(order.Items, item => item.ProductId == product.Id);
        Assert.Contains(order.Items, item => item.ProductId == product2.Id);
        Assert.Distinct(order.Items.Select(item => item.Id));
        Assert.Equal(decimal.MaxValue, order.Total);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Theory]
    [InlineData(0, 2, "unitPrice")]
    [InlineData(-1, 2, "unitPrice")]
    [InlineData(130, 0, "quantity")]
    [InlineData(130, -1, "quantity")]
    public void AddItem_ShouldPreserveExistingItems_WhenAdditionFails(decimal unitPrice, int quantity, string expectedParamName)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        var product2 = CreateProduct("Product test", "Product test description");

        order.AddItem(product, 130m, 2);

        var orderItem = order.Items.Single();
        Guid originalId = orderItem.Id;
        DateTime? originalUpdated = order.UpdatedAt;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(product2, unitPrice, quantity));

        var item1 = Assert.Single(order.Items);

        Assert.Equal(expectedParamName, exception.ParamName);
        Assert.Equal(originalId, item1.Id);
        Assert.Equal(product.Id, item1.ProductId);
        Assert.Equal(product.Name, item1.ProductName);
        Assert.Equal(130m, item1.UnitPrice);
        Assert.Equal(2, item1.Quantity);
        Assert.Equal(260m, item1.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void AddItem_ShouldNotChangeProductStock_WhenItemIsAdded()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        int originalStock = product.StockQuantity;
        DateTime? originalUpdated = product.UpdatedAt;

        order.AddItem(product, 130m, 2);

        var item = Assert.Single(order.Items);

        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(originalUpdated, product.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
    }

    [Theory]
    [InlineData(10, 15)]
    [InlineData(0, 1)]
    [InlineData(5, 100)]
    public void AddItem_ShouldAllowItem_WhenProductStockIsInsufficient(int stockQuantity, int quantity)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct(stockQuantity: stockQuantity);

        DateTime? originalUpdated = product.UpdatedAt;

        order.AddItem(product, 130m, quantity);

        var item = Assert.Single(order.Items);

        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(quantity, item.Quantity);
        Assert.Equal(130m * quantity, item.Subtotal);
        Assert.Equal(130m * quantity, order.Total);
        Assert.Equal(stockQuantity, product.StockQuantity);
        Assert.Equal(originalUpdated, product.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldRemoveItem_WhenItemExists()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item = Assert.Single(order.Items);
        Guid originalId = item.Id;

        order.RemoveItem(originalId);

        Assert.Empty(order.Items);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldUpdateTotal_WhenItemIsRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);
        var monitor = CreateProduct("Monitor", "Monitor Description", 900m, 1);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);
        order.AddItem(monitor, 900m, 1);

        var itemMouse = order.Items.Single(item => item.ProductId == mouse.Id);

        order.RemoveItem(itemMouse.Id);

        Assert.Equal(2, order.Items.Count);
        Assert.DoesNotContain(order.Items, item => item.ProductId == mouse.Id);
        Assert.Contains(order.Items, item => item.ProductId == keyboard.Id);
        Assert.Contains(order.Items, item => item.ProductId == monitor.Id);
        Assert.Equal(1160m, order.Total);
    }

    [Fact]
    public void RemoveItem_ShouldAllowEmptyOrder_WhenLastItemIsRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item = Assert.Single(order.Items);

        order.RemoveItem(item.Id);

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.NotNull(order.UpdatedAt);
    }

    [Fact]
    public void RemoveItem_ShouldUpdateTimestamp_WhenItemIsRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item = Assert.Single(order.Items);
        Guid originalId = item.Id;
        DateTime beforeRemove = DateTime.UtcNow;

        order.RemoveItem(originalId);

        DateTime afterRemove = DateTime.UtcNow;

        Assert.NotNull(order.UpdatedAt);
        Assert.InRange(order.UpdatedAt.Value, beforeRemove, afterRemove);
        Assert.Equal(DateTimeKind.Utc, order.UpdatedAt.Value.Kind);
        Assert.Empty(order.Items);
    }

    [Fact]
    public void RemoveItem_ShouldPreserveOtherProperties_WhenItemIsRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item = Assert.Single(order.Items);
        Guid originalItemId = item.Id;

        Guid originalOrderId = order.Id;
        Guid originalCustomerId = order.CustomerId;
        string originalCustomerName = order.CustomerName;
        OrderStatus originalStatus = order.Status;
        DateTime originalCreated = order.CreatedAt;

        order.RemoveItem(originalItemId);

        Assert.Equal(originalOrderId, order.Id);
        Assert.Equal(originalCustomerId, order.CustomerId);
        Assert.Equal(originalCustomerName, order.CustomerName);
        Assert.Equal(originalStatus, order.Status);
        Assert.Equal(originalCreated, order.CreatedAt);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.NotNull(order.UpdatedAt);
    }

    [Fact]
    public void RemoveItem_ShouldThrowArgumentException_WhenItemIdIsEmpty()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);

        var exception = Assert.Throws<ArgumentException>(() => order.RemoveItem(Guid.Empty));

        Assert.Equal("itemId", exception.ParamName);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenOrderIsEmpty()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);

        Assert.Throws<InvalidOperationException>(() => order.RemoveItem(Guid.NewGuid()));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenItemDoesNotExist()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);

        Guid newId = Guid.NewGuid();
        DateTime? originalUpdated = order.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => order.RemoveItem(newId));
        Assert.Equal(2, order.Items.Count);
        Assert.Contains(order.Items, item => item.ProductId == keyboard.Id);
        Assert.Contains(order.Items, item => item.ProductId == mouse.Id);
        Assert.Equal(500m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldRemoveOnlyTargetItem_WhenSameProductIsAddedTwice()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item1 = Assert.Single(order.Items);
        Guid item1Id = item1.Id;

        order.AddItem(product, 100m, 3);

        var item2 = order.Items.Single(item => item.UnitPrice == 100m);
        Guid item2Id = item2.Id;

        order.RemoveItem(item1Id);

        var remainingItem = Assert.Single(order.Items);
        Assert.DoesNotContain(order.Items, item => item.Id == item1Id);
        Assert.Equal(item2Id, remainingItem.Id);
        Assert.Equal(product.Id, remainingItem.ProductId);
        Assert.Equal(product.Name, remainingItem.ProductName);
        Assert.Equal(100m, remainingItem.UnitPrice);
        Assert.Equal(3, remainingItem.Quantity);
        Assert.Equal(300m, remainingItem.Subtotal);
        Assert.Equal(300m, order.Total);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenProductIdIsProvided()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var item = order.Items.Single();
        Guid itemId = item.Id;
        DateTime? originalUpdated = order.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => order.RemoveItem(product.Id));

        var remainingItem = Assert.Single(order.Items);
        Assert.Equal(itemId, remainingItem.Id);
        Assert.Equal(product.Id, remainingItem.ProductId);
        Assert.Equal(product.Name, remainingItem.ProductName);
        Assert.Equal(130m, remainingItem.UnitPrice);
        Assert.Equal(2, remainingItem.Quantity);
        Assert.Equal(260m, remainingItem.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldPreserveExistingItems_WhenItemIdIsEmpty()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);

        Guid item1Id = Assert.Single(order.Items, item => item.ProductId == keyboard.Id).Id;
        Guid item2Id = Assert.Single(order.Items, item => item.ProductId == mouse.Id).Id;
        DateTime? originalUpdated = order.UpdatedAt;

        var exception = Assert.Throws<ArgumentException>(() => order.RemoveItem(Guid.Empty));

        var itemKeyboard = Assert.Single(order.Items, item => item.ProductId == keyboard.Id);
        var itemMouse = Assert.Single(order.Items, item => item.ProductId == mouse.Id);

        Assert.Equal("itemId", exception.ParamName);
        Assert.Equal(2, order.Items.Count);
        Assert.Contains(order.Items, item => item.Id == item1Id);
        Assert.Contains(order.Items, item => item.Id == item2Id);
        Assert.Equal(500m, order.Total);
        Assert.Equal(130m, itemKeyboard.UnitPrice);
        Assert.Equal(2, itemKeyboard.Quantity);
        Assert.Equal(260m, itemKeyboard.Subtotal);
        Assert.Equal(80m, itemMouse.UnitPrice);
        Assert.Equal(3, itemMouse.Quantity);
        Assert.Equal(240m, itemMouse.Subtotal);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldThrowInvalidOperationException_WhenItemWasAlreadyRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);

        Guid item1Id = Assert.Single(order.Items, item => item.ProductId == keyboard.Id).Id;
        Guid item2Id = Assert.Single(order.Items, item => item.ProductId == mouse.Id).Id;

        order.RemoveItem(item1Id);

        DateTime? originalUpdated = order.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => order.RemoveItem(item1Id));
        var itemRemaining = Assert.Single(order.Items);
        Assert.Equal(item2Id, itemRemaining.Id);
        Assert.DoesNotContain(order.Items, item => item.Id == item1Id);
        Assert.Equal(80m, itemRemaining.UnitPrice);
        Assert.Equal(3, itemRemaining.Quantity);
        Assert.Equal(240m, itemRemaining.Subtotal);
        Assert.Equal(240m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void RemoveItem_ShouldNotChangeProductStock_WhenItemIsRemoved()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 10);

        Guid originalId = order.Items.Single().Id;
        int originalQuantity = product.StockQuantity;
        DateTime? originalUpdated = product.UpdatedAt;

        order.RemoveItem(originalId);

        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Equal(originalQuantity, product.StockQuantity);
        Assert.Equal(originalUpdated, product.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldIncreaseQuantity_WhenNewQuantityIsGreater()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);
        
        Guid itemId = order.Items.Single().Id;
        
        order.ChangeItemQuantity(itemId, 5);

        var item = Assert.Single(order.Items);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(itemId, item.Id);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(650m, item.Subtotal);
        Assert.Equal(650m, order.Total);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldDecreaseQuantity_WhenNewQuantityIsLower()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 5);
        
        Guid itemId = order.Items.Single().Id;
        
        order.ChangeItemQuantity(itemId, 1);

        var item = Assert.Single(order.Items);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(itemId, item.Id);
        Assert.Equal(1, item.Quantity);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(130m, item.Subtotal);
        Assert.Equal(130m, order.Total);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldUpdateTotal_WhenOrderHasMultipleItems()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);
        var monitor = CreateProduct("Monitor", "Monitor Description", 900m, 1);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);
        order.AddItem(monitor, 900m, 1);

        var idKeyboard = order.Items.Single(item => item.ProductId == keyboard.Id).Id;
        var idMouse = order.Items.Single(item => item.ProductId == mouse.Id).Id;
        var idMonitor = order.Items.Single(item => item.ProductId == monitor.Id).Id;
        
        order.ChangeItemQuantity(idKeyboard, 5);
        
        var itemKeyboard =  order.Items.Single(item => item.ProductId == keyboard.Id);
        var itemMouse =  order.Items.Single(item => item.ProductId == mouse.Id);
        var itemMonitor =  order.Items.Single(item => item.ProductId == monitor.Id);
        
        Assert.Equal(3, order.Items.Count);
        Assert.Equal(idKeyboard, itemKeyboard.Id);
        Assert.Equal(idMouse, itemMouse.Id);
        Assert.Equal(idMonitor, itemMonitor.Id);
        Assert.Contains(order.Items, item => item.ProductId == keyboard.Id);
        Assert.Contains(order.Items, item => item.ProductId == mouse.Id);
        Assert.Contains(order.Items, item => item.ProductId == monitor.Id);
        Assert.Equal(5, itemKeyboard.Quantity);
        Assert.Equal(650m, itemKeyboard.Subtotal);
        Assert.Equal(3, itemMouse.Quantity);
        Assert.Equal(240m, itemMouse.Subtotal);
        Assert.Equal(1, itemMonitor.Quantity);
        Assert.Equal(900m, itemMonitor.Subtotal);
        Assert.Equal(1790m, order.Total);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldUpdateTimestamps_WhenQuantityChanges()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);

        var itemId = order.Items.Single().Id;
        var beforeChange = DateTime.UtcNow;
        
        order.ChangeItemQuantity(itemId, 5);
        var afterChange = DateTime.UtcNow;

        var item = Assert.Single(order.Items);

        Assert.NotNull(order.UpdatedAt);
        Assert.NotNull(item.UpdatedAt);
        Assert.InRange(item.UpdatedAt.Value, beforeChange, afterChange);
        Assert.InRange(order.UpdatedAt.Value, beforeChange, afterChange);
        Assert.Equal(DateTimeKind.Utc, item.UpdatedAt.Value.Kind);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(DateTimeKind.Utc, order.UpdatedAt.Value.Kind);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldPreserveOtherProperties_WhenQuantityChanges()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();

        order.AddItem(product, 130m, 2);
        
        var originalItem = Assert.Single(order.Items);
        
        var itemId = originalItem.Id;
        var itemProductId =  originalItem.ProductId;
        var itemProductName =  originalItem.ProductName;
        var itemUnitPrice = originalItem.UnitPrice;
        var itemCreated = originalItem.CreatedAt;
        var itemUpdated = originalItem.UpdatedAt;
        
        var orderId =  order.Id;
        var orderCustomerId = order.CustomerId;
        var orderCustomerName = order.CustomerName;
        var orderStatus = order.Status;
        var orderCreated = order.CreatedAt;
        
        order.ChangeItemQuantity(itemId, 5);

        var item = Assert.Single(order.Items);
        
        Assert.Equal(itemId, item.Id);
        Assert.Equal(itemProductId, item.ProductId);
        Assert.Equal(itemProductName, item.ProductName);
        Assert.Equal(itemUnitPrice, item.UnitPrice);
        Assert.Equal(itemCreated, item.CreatedAt);
        Assert.NotEqual(itemUpdated, item.UpdatedAt);
        Assert.Equal(650m, item.Subtotal);
        Assert.Equal(5, item.Quantity);
        Assert.Equal(orderId, order.Id);
        Assert.Equal(orderCustomerId, order.CustomerId);
        Assert.Equal(orderCustomerName, order.CustomerName);
        Assert.Equal(orderStatus, order.Status);
        Assert.Equal(orderCreated, order.CreatedAt);
        Assert.Equal(650m, order.Total);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowArgumentException_WhenItemIdIsEmpty()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        
        var exception = Assert.Throws<ArgumentException>(() => order.ChangeItemQuantity(Guid.Empty, 5));
        Assert.Equal("itemId", exception.ParamName);
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(int.MinValue)]
    public void ChangeItemQuantity_ShouldThrowArgumentOutOfRangeException_WhenQuantityIsInvalid(int quantity)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var originalItem = Assert.Single(order.Items);
        
        var itemId = originalItem.Id;
        var itemProductId =  originalItem.ProductId;
        var itemUnitPrice = originalItem.UnitPrice;
        var itemUpdated = originalItem.UpdatedAt;
        
        var orderUpdated = order.UpdatedAt;
        
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => order.ChangeItemQuantity(itemId, quantity));
        
        var item = Assert.Single(order.Items);
        
        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(itemId, item.Id);
        Assert.Equal(itemProductId, item.ProductId);
        Assert.Equal(itemUnitPrice, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(260m, item.Subtotal);
        Assert.Equal(itemUpdated, item.UpdatedAt);
        Assert.Equal(260m, order.Total);
        Assert.Equal(orderUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowInvalidOperationException_WhenOrderIsEmpty()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        
        var id = Guid.NewGuid();
        
        Assert.Throws<InvalidOperationException>(()  => order.ChangeItemQuantity(id, 5));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.Total);
        Assert.Null(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowInvalidOperationException_WhenItemDoesNotExist()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80, 3);

        var itemKeyboard = order.Items.Single(item => item.ProductId == keyboard.Id);
        var itemMouse = order.Items.Single(item => item.ProductId == mouse.Id);

        var idKeyboard = itemKeyboard.Id;
        var idMouse = itemMouse.Id;
        var updatedKeyboard = itemKeyboard.UpdatedAt;
        var updatedMouse = itemMouse.UpdatedAt;
        var updatedOrder = order.UpdatedAt;

        var newId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() => order.ChangeItemQuantity(newId, 5));

        var keyboardAfterChange = order.Items.Single(item => item.ProductId == keyboard.Id);
        var mouseAfterChange = order.Items.Single(item => item.ProductId == mouse.Id);

        Assert.Equal(2, order.Items.Count);
        Assert.Equal(keyboardAfterChange.Id, idKeyboard);
        Assert.Equal(mouseAfterChange.Id, idMouse); 
        Assert.Equal(130m, keyboardAfterChange.UnitPrice);
        Assert.Equal(2, keyboardAfterChange.Quantity);
        Assert.Equal(260m, keyboardAfterChange.Subtotal);
        Assert.Equal(80m, mouseAfterChange.UnitPrice);
        Assert.Equal(3, mouseAfterChange.Quantity);
        Assert.Equal(240m, mouseAfterChange.Subtotal);
        Assert.Equal(updatedKeyboard, keyboardAfterChange.UpdatedAt);
        Assert.Equal(updatedMouse, mouseAfterChange.UpdatedAt);
        Assert.Equal(500m, order.Total);
        Assert.Equal(updatedOrder, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldNotChangeState_WhenQuantityIsUnchanged()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var item = order.Items.Single(item => item.ProductId == product.Id);
        
        order.ChangeItemQuantity(item.Id, 5);
        
        var itemAfterChange = Assert.Single(order.Items);
        var itemId = itemAfterChange.Id;
        var itemUpdated = itemAfterChange.UpdatedAt;
        var orderUpdated = order.UpdatedAt;
        
        order.ChangeItemQuantity(itemId, 5);
        
        var currentItem = Assert.Single(order.Items);
        
        Assert.Equal(itemId, currentItem.Id);
        Assert.Equal(product.Id, currentItem.ProductId);
        Assert.Equal(130m, currentItem.UnitPrice);
        Assert.Equal(5, currentItem.Quantity);
        Assert.Equal(650m, currentItem.Subtotal);
        Assert.Equal(650m, order.Total);
        Assert.Equal(itemUpdated, currentItem.UpdatedAt);
        Assert.Equal(orderUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldChangeOnlyTargetItem_WhenSameProductIsAddedTwice()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        order.AddItem(product, 100m, 3);
        
        var item1 = order.Items.Single(item => item.UnitPrice == 130m);
        var item2 = order.Items.Single(item => item.UnitPrice == 100m);
        var item1Id = item1.Id;
        var item2Id = item2.Id;
        var updatedItem2 = item2.UpdatedAt;
        
        order.ChangeItemQuantity(item1Id, 5);
        
        var item1AfterChange = order.Items.Single(item => item.Id == item1Id);
        var item2AfterChange = order.Items.Single(item => item.Id == item2Id);
        
        Assert.Equal(item1Id, item1AfterChange.Id);
        Assert.Equal(item2Id, item2AfterChange.Id);
        Assert.Equal(product.Id, item1AfterChange.ProductId);
        Assert.Equal(product.Id, item2AfterChange.ProductId);
        Assert.Equal(product.Name, item1AfterChange.ProductName);
        Assert.Equal(product.Name, item2AfterChange.ProductName);
        Assert.Equal(130m, item1AfterChange.UnitPrice);
        Assert.Equal(100m, item2AfterChange.UnitPrice);
        Assert.Equal(5, item1AfterChange.Quantity);
        Assert.Equal(3, item2AfterChange.Quantity);
        Assert.Equal(650m, item1AfterChange.Subtotal);
        Assert.Equal(300m, item2AfterChange.Subtotal);
        Assert.NotNull(item1AfterChange.UpdatedAt);
        Assert.Equal(updatedItem2, item2AfterChange.UpdatedAt);
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(950m, order.Total);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowInvalidOperationException_WhenProductIdIsProvided()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        var item = order.Items.Single();
        var itemId = item.Id;
        var itemUpdated = item.UpdatedAt;
        var orderUpdated = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.ChangeItemQuantity(product.Id, 5));
        var itemAfterChange = Assert.Single(order.Items);
        
        Assert.Equal(itemId, itemAfterChange.Id);
        Assert.Equal(product.Id, itemAfterChange.ProductId);
        Assert.Equal(product.Name, itemAfterChange.ProductName);
        Assert.Equal(130m, itemAfterChange.UnitPrice);
        Assert.Equal(2, itemAfterChange.Quantity);
        Assert.Equal(260m, itemAfterChange.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(itemUpdated, itemAfterChange.UpdatedAt);
        Assert.Equal(orderUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowOverflowException_WhenItemSubtotalOverflows()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, decimal.MaxValue, 1);
        
        var item = order.Items.Single();
        var itemId = item.Id;
        var itemUpdated = item.UpdatedAt;
        var orderUpdated = order.UpdatedAt;
        
        Assert.Throws<OverflowException>(() =>  order.ChangeItemQuantity(itemId, 2));
        var itemAfterChange = Assert.Single(order.Items);
        
        Assert.Equal(itemId, itemAfterChange.Id);
        Assert.Equal(product.Id, itemAfterChange.ProductId);
        Assert.Equal(decimal.MaxValue,  itemAfterChange.UnitPrice);
        Assert.Equal(1, itemAfterChange.Quantity);
        Assert.Equal(decimal.MaxValue,  itemAfterChange.Subtotal);
        Assert.Equal(decimal.MaxValue, order.Total);
        Assert.Equal(itemUpdated, itemAfterChange.UpdatedAt);
        Assert.Equal(orderUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldThrowOverflowException_WhenOrderTotalOverflows()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, decimal.MaxValue - 1m, 1);
        order.AddItem(mouse, 1m, 1);
        
        var item1 =  order.Items.Single(item => item.ProductId == keyboard.Id);
        var item2 = order.Items.Single(item => item.ProductId == mouse.Id);
        var item1Id = item1.Id;
        var item2Id =  item2.Id;
        var updatedItem1 = item1.UpdatedAt;
        var updatedItem2 = item2.UpdatedAt;
        var updatedOrder = order.UpdatedAt;
        
        Assert.Throws<OverflowException>(() =>  order.ChangeItemQuantity(item2Id, 2));
        var item1AfterChange = order.Items.Single(item => item.Id == item1Id);
        var item2AfterChange = order.Items.Single(item => item.Id == item2Id);
        
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(item1Id, item1AfterChange.Id);
        Assert.Equal(item2Id, item2AfterChange.Id);
        Assert.Equal(decimal.MaxValue - 1m, item1AfterChange.UnitPrice);
        Assert.Equal(1m, item2AfterChange.UnitPrice);
        Assert.Equal(1, item1AfterChange.Quantity);
        Assert.Equal(1, item2AfterChange.Quantity);
        Assert.Equal(decimal.MaxValue - 1m, item1AfterChange.Subtotal);
        Assert.Equal(1m, item2AfterChange.Subtotal);
        Assert.Equal(decimal.MaxValue, order.Total);
        Assert.Equal(updatedItem1, item1AfterChange.UpdatedAt);
        Assert.Equal(updatedItem2, item2AfterChange.UpdatedAt);
        Assert.Equal(updatedOrder, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldAllowChange_WhenTotalReachesDecimalMaxValue()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, decimal.MaxValue - 2m, 1);
        order.AddItem(mouse, 1m, 1);
        
        var item1 =  order.Items.Single(item => item.ProductId == keyboard.Id);
        var item2 = order.Items.Single(item => item.ProductId == mouse.Id);
        var item1Id = item1.Id;
        var item2Id =  item2.Id;
        var updatedItem1 = item1.UpdatedAt;
        
        order.ChangeItemQuantity(item2Id, 2);
        var item1AfterChange = order.Items.Single(item => item.Id == item1Id);
        var item2AfterChange = order.Items.Single(item => item.Id == item2Id);
        
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(item1Id, item1AfterChange.Id);
        Assert.Equal(item2Id, item2AfterChange.Id);
        Assert.Equal(decimal.MaxValue - 2m, item1AfterChange.UnitPrice);
        Assert.Equal(1, item1AfterChange.Quantity);
        Assert.Equal(decimal.MaxValue - 2m, item1AfterChange.Subtotal);
        Assert.Equal(updatedItem1, item1AfterChange.UpdatedAt);
        Assert.Equal(1m, item2AfterChange.UnitPrice);
        Assert.Equal(2, item2AfterChange.Quantity);
        Assert.Equal(2m, item2AfterChange.Subtotal);
        Assert.Equal(decimal.MaxValue, order.Total);
        Assert.NotNull(item2AfterChange.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void ChangeItemQuantity_ShouldAllowDecrease_WhenOrderTotalIsDecimalMaxValue()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, decimal.MaxValue - 2m, 1);
        order.AddItem(mouse, 1m, 2);
        
        var item1 =  order.Items.Single(item => item.ProductId == keyboard.Id);
        var item2 = order.Items.Single(item => item.ProductId == mouse.Id);
        var item1Id = item1.Id;
        var item2Id =  item2.Id;
        var updatedItem1 = item1.UpdatedAt;
        
        order.ChangeItemQuantity(item2Id, 1);
        
        var item1AfterChange = order.Items.Single(item => item.Id == item1Id);
        var item2AfterChange = order.Items.Single(item => item.Id == item2Id);
        
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(item1Id, item1AfterChange.Id);
        Assert.Equal(item2Id, item2AfterChange.Id);
        Assert.Equal(decimal.MaxValue - 2m, item1AfterChange.UnitPrice);
        Assert.Equal(1, item1AfterChange.Quantity);
        Assert.Equal(decimal.MaxValue - 2m, item1AfterChange.Subtotal);
        Assert.Equal(updatedItem1, item1AfterChange.UpdatedAt);
        Assert.Equal(1m, item2AfterChange.UnitPrice);
        Assert.Equal(1, item2AfterChange.Quantity);
        Assert.Equal(1m, item2AfterChange.Subtotal);
        Assert.Equal(decimal.MaxValue - 1m, order.Total);
        Assert.NotNull(item2AfterChange.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Theory]
    [InlineData(2, 5)]
    [InlineData(5, 2)]
    public void ChangeItemQuantity_ShouldNotChangeProductStock_WhenQuantityChanges(int initialQuantity, int newQuantity)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, initialQuantity);
        
        var originalItem = order.Items.Single();
        var originalItemId =  originalItem.Id;
        var originalProductStock = product.StockQuantity;
        var originalProductUpdates = product.UpdatedAt;
        
        order.ChangeItemQuantity(originalItemId, newQuantity);
        
        var item = Assert.Single(order.Items);
        Assert.Equal(originalItemId, item.Id);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(130m, item.UnitPrice);
        Assert.Equal(newQuantity, item.Quantity);
        Assert.Equal(130m * newQuantity, item.Subtotal);
        Assert.Equal(130m * newQuantity, order.Total);
        Assert.Equal(originalProductStock, product.StockQuantity);
        Assert.Equal(originalProductUpdates, product.UpdatedAt);
        Assert.NotNull(item.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Theory]
    [InlineData(10, 2, 15)]
    [InlineData(0, 1, 5)]
    [InlineData(5, 2, 100)]
    public void ChangeItemQuantity_ShouldAllowChange_WhenProductStockIsInsufficient(int stockQuantity, int initialQuantity, int newQuantity)
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct(stockQuantity:  stockQuantity);
        
        order.AddItem(product, 130m, initialQuantity);
        var originalItem = order.Items.Single();
        var originalItemId =  originalItem.Id;
        var originalProductUpdate = product.UpdatedAt;
        
        order.ChangeItemQuantity(originalItemId, newQuantity);
        var item = Assert.Single(order.Items);
        Assert.Equal(originalItemId, item.Id);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(130m,  item.UnitPrice);
        Assert.Equal(newQuantity, item.Quantity);
        Assert.Equal(130m * newQuantity, item.Subtotal);
        Assert.Equal(130m * newQuantity, order.Total);
        Assert.Equal(stockQuantity, product.StockQuantity);
        Assert.Equal(originalProductUpdate, product.UpdatedAt);
        Assert.NotNull(item.UpdatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Items_ShouldNotExposeMutableList()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        var items = order.Items;
        
        Assert.IsNotType<List<OrderItem>>(items);
        Assert.Single(items);
        Assert.Equal(260m, order.Total);
    }

    [Fact]
    public void Items_ShouldThrowNotSupportedException_WhenAddingItemExternally()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        var originalItemId = Assert.Single(order.Items).Id;
        var originalUpdated = order.UpdatedAt;

        var orderItem = new OrderItem(product.Id, product.Name, 100m, 3);
        
        var collection = (ICollection<OrderItem>)order.Items;
        
        Assert.Throws<NotSupportedException>(() => collection.Add(orderItem));
        var item = Assert.Single(order.Items);
        Assert.Equal(originalItemId, item.Id);
        Assert.DoesNotContain(order.Items, wrongItem => wrongItem.Id == orderItem.Id);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Items_ShouldThrowNotSupportedException_WhenRemovingItemExternally()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        var orderItem = Assert.Single(order.Items);
        var originalItemId = orderItem.Id;
        var originalUpdated = order.UpdatedAt;
        
        var collection = (ICollection<OrderItem>)order.Items;
        
        Assert.Throws<NotSupportedException>(() => collection.Remove(orderItem));
        
        var item = Assert.Single(order.Items);
        Assert.Equal(originalItemId, item.Id);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(260m, item.Subtotal);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Items_ShouldThrowNotSupportedException_WhenClearingCollectionExternally()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 3);

        order.AddItem(keyboard, 130m, 2);
        order.AddItem(mouse, 80m, 3);
        
        var item1 =  order.Items.Single(item => item.ProductId == keyboard.Id);
        var item2 = order.Items.Single(item => item.ProductId == mouse.Id);
        var item1Id = item1.Id;
        var item2Id =  item2.Id;
        var updatedOrder = order.UpdatedAt;
        
        var collection = (ICollection<OrderItem>)order.Items;
        
        Assert.Throws<NotSupportedException>(() => collection.Clear());
        
        var item1AfterChange = order.Items.Single(item => item.Id == item1Id);
        var item2AfterChange = order.Items.Single(item => item.Id == item2Id);
        
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(item1Id, item1AfterChange.Id);
        Assert.Equal(item2Id, item2AfterChange.Id);
        Assert.Equal(260m, item1AfterChange.Subtotal);
        Assert.Equal(240m, item2AfterChange.Subtotal);
        Assert.Equal(500m, order.Total);
        Assert.Equal(updatedOrder, order.UpdatedAt);
        Assert.Equal(OrderStatus.Draft, order.Status);
    }

    [Fact]
    public void Confirm_ShouldChangeStatusToConfirmed_WhenOrderHasItems()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);

        var originalCreated = order.CreatedAt;

        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(originalCreated, order.CreatedAt);
        Assert.Equal(260m, order.Total);
        Assert.NotNull(order.UpdatedAt);
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenOrderHasNoItems()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        var originalUpdated =  order.UpdatedAt;
        var originalCreated =  order.CreatedAt;
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        Assert.Throws<InvalidOperationException>(() => order.Confirm(products));
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Empty(order.Items);
        Assert.Equal(0m,  order.Total);
        Assert.Equal(originalCreated, order.CreatedAt);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void Confirm_ShouldNotUpdateTimestamp_WhenOrderIsAlreadyConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        var originalUpdated = order.UpdatedAt;
        
        order.Confirm(products);
        
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Single(order.Items);
        Assert.Equal(260m, order.Total);
    }

    [Fact]
    public void Complete_ShouldChangeStatusToCompleted_WhenOrderIsConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        var originalCreated = order.CreatedAt;
        var originalUpdated = order.UpdatedAt;
        
        order.Complete();
        
        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(originalCreated, order.CreatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.True(order.UpdatedAt >= originalUpdated);
        Assert.Equal(260m, order.Total);
    }

    [Fact]
    public void Complete_ShouldThrowInvalidOperationException_WhenOrderIsDraft()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var originalUpdated = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Complete());
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(260m,  order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void Complete_ShouldNotUpdateTimestamp_WhenOrderIsAlreadyCompleted()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        order.Complete();
        
        var originalUpdated = order.UpdatedAt;
        
        order.Complete();
        
        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.Equal(originalUpdated,  order.UpdatedAt);
    }

    [Fact]
    public void Cancel_ShouldChangeStatusToCancelled_WhenOrderIsDraft()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.AddItem(product, 130m, 2);
        
        var originalCreated = order.CreatedAt;
        var originalUpdated = order.UpdatedAt;
        
        order.Cancel(products);
        
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalCreated, order.CreatedAt);
        Assert.NotNull(order.UpdatedAt);
        Assert.True(order.UpdatedAt >= originalUpdated);
    }

    [Fact]
    public void Cancel_ShouldChangeStatusToCancelled_WhenOrderIsConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);

        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        var originalUpdated = order.UpdatedAt;
        
        order.Cancel(products);
        
        Assert.Equal(OrderStatus.Cancelled, order.Status); 
        Assert.Single(order.Items);
        Assert.Equal(260m, order.Total);
        Assert.NotNull(order.UpdatedAt);
        Assert.True(order.UpdatedAt >= originalUpdated);
    }

    [Fact]
    public void Cancel_ShouldNotUpdateTimestamp_WhenOrderIsAlreadyCancelled()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.AddItem(product, 130m, 2);
        order.Cancel(products);
        
        var originalUpdated = order.UpdatedAt;
        
        order.Cancel(products);
        
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void Cancel_ShouldThrowInvalidOperationException_WhenOrderIsCompleted()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 2);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        order.Complete();
        
        var originalUpdated  = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Cancel(products));
        Assert.Equal(OrderStatus.Completed, order.Status);
        Assert.Single(order.Items);
        Assert.Equal(260m, order.Total);
        Assert.Equal(originalUpdated, order.UpdatedAt);
    }

    [Fact]
    public void Confirm_ShouldRemoveStock_WhenOrderIsConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        Assert.Equal(7, product.StockQuantity);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(390m, order.Total);
        Assert.NotNull(order.UpdatedAt);
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenProductIsNotFound()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);

        var products = new Dictionary<Guid, Product>();
        var originalUpdated = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Confirm(products));
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(10, product.StockQuantity);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenProductIsInactive()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        product.Deactivate();
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        var originalStockQuantity = product.StockQuantity;
        var originalUpdated = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Confirm(products));
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(originalStockQuantity, product.StockQuantity);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Confirm_ShouldThrowInvalidOperationException_WhenProductHasInsufficientStock()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct(stockQuantity: 2);
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        var originalStockQuantity = product.StockQuantity;
        var originalUpdated = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Confirm(products));
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(originalStockQuantity, product.StockQuantity);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Confirm_ShouldNotChangeAnyStock_WhenOneOfMultipleProductsHasInsufficientStock()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 1);
        
        order.AddItem(keyboard, 130m, 3);
        order.AddItem(mouse, 80, 2);

        var products = new Dictionary<Guid, Product>()
        {
            { keyboard.Id, keyboard },
            { mouse.Id, mouse }
        };
        
        var originalMouseStock = mouse.StockQuantity;
        var originalKeyboardStock = keyboard.StockQuantity;
        var originalUpdated =  order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Confirm(products));
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.Equal(originalKeyboardStock, keyboard.StockQuantity);
        Assert.Equal(originalMouseStock, mouse.StockQuantity);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Single(order.Items, item => item.ProductId == keyboard.Id);
        Assert.Single(order.Items, item => item.ProductId == mouse.Id);
    }

    [Fact]
    public void Confirm_ShouldNotRemoveStock_WhenOrderIsAlreadyConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        var originalStock = product.StockQuantity;
        var originalUpdated = order.UpdatedAt;
        
        order.Confirm(products);
        
        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }
    
    [Fact]
    public void Cancel_ShouldRestoreStock_WhenOrderIsConfirmed()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        
        Assert.Equal(7, product.StockQuantity);
        
        order.Cancel(products);
        
        Assert.Equal(10,  product.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void Cancel_ShouldNotChangeStock_WhenOrderIsDraft()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var originalUpdatedAt = product.UpdatedAt;
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Cancel(products);
        
        Assert.Equal(10,  product.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(originalUpdatedAt, product.UpdatedAt);
        Assert.Single(order.Items);
        Assert.Equal(390m, order.Total);
    }

    [Fact]
    public void Cancel_ShouldNotRestoreStockAgain_WhenOrderIsAlreadyCancelled()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        order.Cancel(products);
        
        var originalStock = product.StockQuantity;
        var originalUpdated = order.UpdatedAt;
        var originalUpdatedProduct = product.UpdatedAt;
        
        order.Cancel(products);
        
        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(originalUpdated, order.UpdatedAt);
        Assert.Equal(originalUpdatedProduct, product.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Cancel_ShouldRestoreStock_WhenProductIsInactive()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);
        product.Deactivate();
        
        order.Cancel(products);
        
        Assert.Equal(10, product.StockQuantity);
        Assert.False(product.IsActive);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Cancel_ShouldRestoreAllStocks_WhenOrderHasMultipleProducts()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 5);
        
        order.AddItem(keyboard, 130m, 3);
        order.AddItem(mouse, 80, 2);

        var products = new Dictionary<Guid, Product>()
        {
            { keyboard.Id, keyboard },
            { mouse.Id, mouse }
        };  
        
        order.Confirm(products);
        
        order.Cancel(products);
        
        Assert.Equal(10, keyboard.StockQuantity);
        Assert.Equal(5, mouse.StockQuantity);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(550m, order.Total);
        Assert.NotNull(keyboard.UpdatedAt);
        Assert.NotNull(mouse.UpdatedAt);
    }

    [Fact]
    public void Cancel_ShouldThrowInvalidOperationException_WhenProductIsNotFound()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var product = CreateProduct();
        
        order.AddItem(product, 130m, 3);
        
        var products = new Dictionary<Guid, Product>()
        {
            { product.Id, product }
        };
        
        order.Confirm(products);

        var originalTimeProduct = product.UpdatedAt;
        var originalTimeOrder = order.UpdatedAt;
        
        Assert.Throws<InvalidOperationException>(() => order.Cancel(new Dictionary<Guid, Product>()));
        Assert.Equal(7, product.StockQuantity);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(originalTimeOrder, order.UpdatedAt);
        Assert.Equal(originalTimeProduct, product.UpdatedAt);
        Assert.Equal(390m, order.Total);
        Assert.Single(order.Items);
    }

    [Fact]
    public void Cancel_ShouldNotChangeAnyStock_WhenOneOfMultipleProductsIsNotFound()
    {
        var customer = CreateCustomer();
        var order = CreateOrder(customer);
        var keyboard = CreateProduct();
        var mouse = CreateProduct("Mouse", "Mouse Description", 80m, 5);
        
        order.AddItem(keyboard, 130m, 3);
        order.AddItem(mouse, 80, 2);

        var products = new Dictionary<Guid, Product>()
        {
            { keyboard.Id, keyboard },
            { mouse.Id, mouse }
        };  
        
        order.Confirm(products);

        var originalOrderTime = order.UpdatedAt;
        var originalKeyboardTime = keyboard.UpdatedAt;
        var originalMouseTime = mouse.UpdatedAt;

        var invalidProducts = new Dictionary<Guid, Product>()
        {
            { keyboard.Id, keyboard }
        };
        
        Assert.Throws<InvalidOperationException>(() => order.Cancel(invalidProducts));
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(originalOrderTime, order.UpdatedAt);
        Assert.Equal(originalKeyboardTime, keyboard.UpdatedAt);
        Assert.Equal(originalMouseTime, mouse.UpdatedAt);
        Assert.Equal(7, keyboard.StockQuantity);
        Assert.Equal(3, mouse.StockQuantity);
        Assert.Equal(550m, order.Total);
    }
}


