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

    [Fact]
    public void Constructor_ShouldCreateValidOrder()
    {
        var customer = CreateCustomer();
        DateTime createdAtOriginal = customer.CreatedAt;

        var order = CreateOrder(customer);
        DateTime timeAfterOrderCreate = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal(order.CustomerId, customer.Id);
        Assert.Equal(order.CustomerName, customer.Name);
        Assert.Equal(OrderStatus.Draft, order.Status);
        Assert.InRange(order.CreatedAt, createdAtOriginal, timeAfterOrderCreate);
        Assert.Equal(DateTimeKind.Utc, order.CreatedAt.Kind);
        Assert.Null(order.UpdatedAt);
    }

}
