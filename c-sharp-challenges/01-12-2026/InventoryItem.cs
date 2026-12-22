namespace c_sharp_challenges._01_12_2026;

public class InventoryItem
{
    public int Stock { get; private set; }

    public InventoryItem(int initialStock)
    {
        if (initialStock < 0) throw new ArgumentOutOfRangeException();
        Stock = initialStock;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException();
        Stock += quantity;
    }

    public bool TryRemoveStock(int quantity)
    {
        if (quantity <= 0 || quantity > Stock) return false;
        Stock -= quantity;
        return true;
    }
}

/*1. The constructor must accept an initial stock quantity greater than or equal to zero. Negative initial stock must throw `ArgumentOutOfRangeException`.
2. `Restock(quantity)` must increase stock by the supplied quantity. A quantity less than or equal to zero must throw `ArgumentOutOfRangeException`.
3. `TryRemoveStock(quantity)` must return `true` and decrease stock when the requested quantity is positive and available.
4. If the requested removal quantity is zero, negative, or greater than the available stock, return `false` without changing the stock.
5. The `Stock` property must not be directly modifiable from outside the class.*/