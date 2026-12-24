using OrderManagement.Domain.Enums;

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
    public DateTime? UpdatedAt { get; private set; }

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

    public void AddItem(Product product, decimal unitPrice, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (!product.IsActive)
        {
            throw new InvalidOperationException("Cannot add an inactive product to the order.");
        }

        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException("Items can only be added to draft orders.");
        }

        var item = new OrderItem(product.Id, product.Name, unitPrice, quantity);

        _ = Total + item.Subtotal;

        _items.Add(item);

        UpdateTimestamp();
    }

    public void RemoveItem(Guid itemId)
    {
        if (itemId == Guid.Empty)
        {
            throw new ArgumentException(
                "Item ID cannot be empty.",
                nameof(itemId)
            );
        }

        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException("Items can only be removed from draft orders.");
        }


        var orderItem = _items.SingleOrDefault(item => item.Id == itemId);

        if (orderItem is null)
        {
            throw new InvalidOperationException("Item ID not found.");
        }

        _items.Remove(orderItem);

        UpdateTimestamp();

    }

    public void ChangeItemQuantity(Guid itemId, int quantity)
    {
        if (itemId == Guid.Empty)
        {
            throw new ArgumentException("ItemId should not be empty", nameof(itemId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity should not be bellow or equal 0");
        }

        if (Status != OrderStatus.Draft)
        {
            throw new InvalidOperationException("Item quantities can only be changed in draft orders");
        }

        var item = _items.SingleOrDefault(item => item.Id == itemId);

        if (item is null)
        {
            throw new InvalidOperationException("Item ID not found.");
        }

        if (quantity == item.Quantity)
        {
            return;
        }

        decimal newSubtotal = item.UnitPrice * quantity;

        _ = Total - item.Subtotal + newSubtotal;

        item.ChangeQuantity(quantity);

        UpdateTimestamp();

    }
    
    public void Confirm(IReadOnlyDictionary<Guid, Product> products)
    {
        
        if (Status == OrderStatus.Confirmed)
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(products);
        
        if (Status == OrderStatus.Completed)
        {
            throw new InvalidOperationException("Cannot confirm your order if it is completed.");
        }

        if (Status == OrderStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot confirm your order if it is cancelled.");
        }

        if (Status == OrderStatus.Draft && !_items.Any())
        {
            throw new InvalidOperationException("Cannot confirm an order without items.");
        }

        var productsToUpdate = new List<(Product Product, int Quantity)>();

        foreach (var item in _items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
            {
                throw new InvalidOperationException($"Cannot find '{item.ProductName}'");
            }

            if (!product.IsActive)
            {
                throw new InvalidOperationException("Cannot confirm order with an inactive item.");
            }
            
            if (product.StockQuantity < item.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product '{item.ProductName}'.");
            }
            
            productsToUpdate.Add((product, item.Quantity));
        }

        foreach (var item in productsToUpdate)
        {
            item.Product.RemoveStock(item.Quantity);
        }
        
        Status = OrderStatus.Confirmed;
        UpdateTimestamp();
    }

    public void Complete()
    {
        switch (Status)
        {
            case OrderStatus.Draft:
                throw new InvalidOperationException("Cannot complete your order if it is draft.");
            case OrderStatus.Cancelled:
                throw new InvalidOperationException("Cannot complete your order if it is cancelled.");
            case OrderStatus.Confirmed:
                Status = OrderStatus.Completed;
                UpdateTimestamp();
                return;
            case OrderStatus.Completed:
                return;
            default:
                throw new InvalidOperationException($"Cannot complete order in status '{Status}'.");
        }
    }

    public void Cancel(IReadOnlyDictionary<Guid, Product> products)
    {
        switch (Status)
        {
            case OrderStatus.Completed:
                throw new InvalidOperationException("Cannot cancel your order if it is completed.");
            case OrderStatus.Cancelled:
                return;
            case OrderStatus.Draft:
                Status = OrderStatus.Cancelled;
                UpdateTimestamp();
                return;
            case OrderStatus.Confirmed:
                
                ArgumentNullException.ThrowIfNull(products);
                
                var productsToUpdate = new List<(Product Product, int Quantity)>();

                foreach (var item in _items)
                {
                    if (!products.TryGetValue(item.ProductId, out var product))
                    {
                        throw new InvalidOperationException($"Cannot find '{item.ProductName}'");
                    }
                    
                    _ = checked(product.StockQuantity + item.Quantity);
                    
                    productsToUpdate.Add((product, item.Quantity));
                }

                foreach (var item in productsToUpdate)
                {
                   item.Product.AddStock(item.Quantity);
                }
                
                Status = OrderStatus.Cancelled;
                UpdateTimestamp();
                return;
            default:
                throw new InvalidOperationException($"Cannot cancel order in status '{Status}'.");
        }
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
