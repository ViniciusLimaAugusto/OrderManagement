using OrderManagement.Domain.Entities;

namespace OrderManagement.Domain.Tests.Entities;

public class ProductTests
{
    private static Product CreateProduct(
        string name = "Keyboard",
        string description = "Mechanical keyboard",
        decimal price = 250m,
        int stockQuantity = 10)
    {
        return new Product(name, description, price, stockQuantity);
    }
    [Fact]
    public void Constructor_ShouldCreateValidProduct()
    {
        string name = "Keyboard";
        string description = "Mechanical keyboard";
        decimal price = 250m;
        int stockQuantity = 10;

        var product = new Product(name, description, price, stockQuantity);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal(product.Name, name);
        Assert.Equal(product.Description, description);
        Assert.Equal(product.Price, price);
        Assert.Equal(product.StockQuantity, stockQuantity);
        Assert.True(product.IsActive);
        Assert.Null(product.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("  ")]

    public void Constructor_ShouldThrowException_WhenNameIsInvalid(string? name)
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateProduct(name: name!));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("  ")]

    public void Constructor_ShouldThrowException_WhenDescriptionIsInvalid(string? description)
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateProduct(description: description!));

        Assert.Equal("description", exception.ParamName);
    }

    [Theory]
    [InlineData(-250)]
    [InlineData(-1)]
    [InlineData(0)]
    public void Constructor_ShouldThrowException_WhenPriceIsInvalid(int price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateProduct(price: price));
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_ShouldThrowException_WhenStockQuantityIsInvalid(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateProduct(stockQuantity: quantity));
    }

    [Fact]
    public void Constructor_ShouldCreateProduct_WhenStockQuantityIsZero()
    {
        var product = CreateProduct(stockQuantity: 0);

        Assert.Equal(0, product.StockQuantity);
    }

    [Fact]
    public void ChangeName_ShouldUpdateProduct_WhenNameIsChanged()
    {

        var product = CreateProduct();
        string newName = "Gaming Keyboard";

        product.ChangeName(newName);

        Assert.Equal(product.Name, newName);
        Assert.NotNull(product.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ChangeName_ShouldThrowException_WhenNameIsInvalid(string? name)
    {
        var product = CreateProduct(); 
        string originalName = product.Name;
        DateTime? updateDate = product.UpdatedAt;

        var exception = Assert.Throws<ArgumentException>(() => product.ChangeName(name!));

        Assert.Equal("name", exception.ParamName);
        Assert.Equal(product.Name, originalName);
        Assert.Equal(product.UpdatedAt, updateDate);

    }

    [Fact]
    public void ChangeName_ShouldNotUpdateProduct_WhenNameIsSame()
    {
        var product = CreateProduct();
        string originalName = product.Name;
        DateTime? updateDate = product.UpdatedAt;
        product.ChangeName(originalName);
        Assert.Equal(product.Name, originalName);
        Assert.Equal(product.UpdatedAt, updateDate);
    }

    [Fact]
    public void ChangeDescription_ShouldUpdateProduct_WhenDescriptionIsChanged()
    {
        var product = CreateProduct();
        var newDescription = "RGB Mechanical Keyboard";

        product.ChangeDescription(newDescription);

        Assert.Equal(product.Description, newDescription);
        Assert.NotNull(product.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ChangeDescription_ShouldThrowException_WhenDescriptionIsInvalid(string? description)
    {
        var product = CreateProduct();
        string originalDescription = product.Description;
        DateTime? updateDate = product.UpdatedAt;
        var exception = Assert.Throws<ArgumentException>(() => product.ChangeDescription(description!));
        Assert.Equal(exception.ParamName, "description");
        Assert.Equal(product.Description, originalDescription);
        Assert.Equal(product.UpdatedAt, updateDate);
    }

    [Fact]
    public void ChangeDescription_ShouldNotUpdateProduct_WhenDescriptionIsSame()
    {
        var product = CreateProduct();
        string originalDescription = product.Description;
        DateTime? originalUpdate = product.UpdatedAt;

        product.ChangeDescription(originalDescription);

        Assert.Equal(product.Description, originalDescription);
        Assert.Equal(product.UpdatedAt, originalUpdate);
    }

    [Fact]
    public void ChangePrice_ShouldUpdateProduct_WhenPriceIsChanged()
    {
        var product = CreateProduct();
        decimal newPrice = 300m;

        product.ChangePrice(newPrice);

        Assert.Equal(product.Price, newPrice);
        Assert.NotNull(product.UpdatedAt);
    }

    [Theory]
    [InlineData(-250)]
    [InlineData(0)]
    public void ChangePrice_ShouldThrowException_WhenPriceIsInvalid(decimal price)
    {
        var product = CreateProduct();
        decimal originalPrice = product.Price;
        DateTime? updateDate = product.UpdatedAt;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(price));
        Assert.Equal("price", exception.ParamName);
        Assert.Equal(originalPrice, product.Price);
        Assert.Equal(updateDate, product.UpdatedAt);
    }

    [Fact]
    public void ChangePrice_ShouldNotUpdateProduct_WhenPriceIsSame()
    {
        var product = CreateProduct();
        decimal originalPrice = product.Price;
        DateTime? originalUpdateAt = product.UpdatedAt;
        
        product.ChangePrice(originalPrice);

        Assert.Equal(originalPrice, product.Price);
        Assert.Equal(originalUpdateAt, product.UpdatedAt);
    }

    [Fact]
    public void AddStock_ShouldIncreaseStockQuantity_WhenQuantityIsValid()
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;

        product.AddStock(5);

        Assert.Equal(originalStock + 5, product.StockQuantity);
        Assert.NotNull(product.UpdatedAt);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    [InlineData(0)]
    public void AddStock_ShouldThrowException_WhenQuantityIsInvalid(int quantity)
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;
        DateTime? originalUpdate = product.UpdatedAt;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => product.AddStock(quantity));

        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(originalUpdate, product.UpdatedAt);
    }

    [Fact]
    public void AddStock_ShouldThrowException_WhenStockOverflows()
    {
        var product = CreateProduct(stockQuantity: int.MaxValue);
        
        Assert.Throws<OverflowException>(() => product.AddStock(1));
        Assert.Equal(int.MaxValue, product.StockQuantity);
        Assert.Null(product.UpdatedAt);
    }

    [Fact]
    public void RemoveStock_ShouldDecreaseStockQuantity_WhenQuantityIsValid()
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;
        DateTime? originalUpdate = product.UpdatedAt;

        product.RemoveStock(5);

        Assert.Equal(originalStock - 5, product.StockQuantity);
        Assert.NotEqual(originalUpdate, product.UpdatedAt);
    }

    [Fact]
    public void RemoveStock_ShouldAllowZeroStock_WhenRemovingAllStock()
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;
        DateTime? originalUpdate = product.UpdatedAt;

        product.RemoveStock(originalStock);

        Assert.Equal(0, product.StockQuantity);
        Assert.NotEqual(originalUpdate, product.UpdatedAt);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(-1)]
    [InlineData(0)]
    public void RemoveStock_ShouldThrowException_WhenQuantityIsInvalid(int quantity)
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;
        DateTime? originalUpdate = product.UpdatedAt;

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => product.RemoveStock(quantity));

        Assert.Equal("quantity", exception.ParamName);
        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(originalUpdate, product.UpdatedAt);
    }

    [Fact]
    public void RemoveStock_ShouldThrowException_WhenStockIsInsufficient()
    {
        var product = CreateProduct();
        int originalStock = product.StockQuantity;
        DateTime? originalUpdate = product.UpdatedAt;

        Assert.Throws<InvalidOperationException>(() => product.RemoveStock(originalStock + 1));

        Assert.Equal(originalStock, product.StockQuantity);
        Assert.Equal(originalUpdate, product.UpdatedAt);
    }

    [Fact]
    public void Activate_ShouldActivateProduct_WhenProductIsInactive()
    {
        var product = CreateProduct();
        product.Deactivate();

        product.Activate();

        Assert.True(product.IsActive);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Activate_ShouldNotUpdateProduct_WhenProductIsAlreadyActive()
    {
        var product = CreateProduct();
        DateTime? originalUpdate = product.UpdatedAt;

        product.Activate();
        
        Assert.True(product.IsActive);
        Assert.Equal(originalUpdate, product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldDeactivateProduct_WhenProductIsActive()
    {
        var product = CreateProduct();
        
        product.Deactivate();

        Assert.False(product.IsActive);
        Assert.NotNull(product.UpdatedAt);
    }

    [Fact]
    public void Deactivate_ShouldNotUpdateProduct_WhenProductIsAlreadyInactive()
    {
        var product = CreateProduct();
        product.Deactivate();
        DateTime? originalUpdate = product.UpdatedAt;

        product.Deactivate();

        Assert.False(product.IsActive);
        Assert.Equal(originalUpdate, product.UpdatedAt);
    }
}
