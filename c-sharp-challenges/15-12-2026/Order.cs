namespace c_sharp_challenges._15_12_2026;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public class Order
{
    public OrderStatus Status { get; private set; }

    public Order()
    {
        Status = OrderStatus.Pending;
    }

    public bool TryChangeStatus(OrderStatus newStatus)
    {
        if (Status == OrderStatus.Pending && (newStatus == OrderStatus.Confirmed || newStatus == OrderStatus.Cancelled))
        {
            Status = newStatus;
            return true;
        }

        if (Status == OrderStatus.Confirmed && (newStatus == OrderStatus.Shipped || newStatus == OrderStatus.Cancelled))
        {
            Status = newStatus;
            return true;
        }

        if (Status == OrderStatus.Shipped && newStatus == OrderStatus.Delivered)
        {
            Status = newStatus;
            return true;
        }
        
        return false;
    }
}

/*Create an `Order` class and an `OrderStatus` enum.

1. Define these statuses: `Pending`, `Confirmed`, `Shipped`, `Delivered`, and `Cancelled`.
2. Every new order must start with the `Pending` status.
3. Implement `TryChangeStatus(OrderStatus newStatus)`, returning `true` when the change is allowed and `false` otherwise.
4. Only allow these transitions:
- `Pending` → `Confirmed` or `Cancelled`
- `Confirmed` → `Shipped` or `Cancelled`
- `Shipped` → `Delivered`
- `Delivered` and `Cancelled` are terminal statuses.
5. If a transition is invalid, the order's current status must remain unchanged.*/