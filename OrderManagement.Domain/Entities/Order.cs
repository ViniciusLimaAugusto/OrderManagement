using OrderManagement.Domain.Enums;
using System.Linq;

namespace OrderManagement.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; }
    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal Total => _items.Sum(item => item.Subtotal);
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; } = null;

    public Order(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        if (!customer.IsActive)
        {
            throw new InvalidOperationException("Cannot create an order for an inactive customer.");
        }

        Id = Guid.NewGuid();
        CustomerId = customer.Id;
        CustomerName = customer.Name;
        Status = OrderStatus.Draft;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

}
