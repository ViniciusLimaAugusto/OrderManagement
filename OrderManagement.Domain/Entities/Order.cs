using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    public IReadOnlyCollection<OrderItem> Items { get; private set; }
    public decimal Total { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public Order(Customer customer)
    {
        if(customer is null)
        {
            throw new ArgumentNullException("customer");
        }

        if(customer.IsActive is false)
        {
            throw new InvalidOperationException("Customer should be active");
        }

        Id = Guid.NewGuid();
        CustomerId = customer.Id;
        CustomerName = customer.Name;
        Items = [];
        Total = 0;
        Status = OrderStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

}
