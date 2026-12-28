using c_sharp_challenges._01_12_2026;

namespace c_sharp_challenges_tests;

public class InventoryItemTests
{
    [Fact]
    public void Constructor_Works_For_Valid_Initial_Stock()
    {
        var inventory = new InventoryItem(10);
        Assert.Equal(10, inventory.Stock);
        
    }

    [Fact]
    public void Restocking_Works_With_Valid_Input()
    {
        var inventory = new InventoryItem(10);
        inventory.Restock(5);
        Assert.Equal(15, inventory.Stock);
    }

    [Fact]
    public void Remove_Stock_With_Valid_Input()
    {
        var inventory = new InventoryItem(10);
        var removed = inventory.TryRemoveStock(4);
        Assert.True(removed);
        Assert.Equal(6, inventory.Stock);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(0)]
    [InlineData(-2)]
    public void Return_False_For_Invalid_Input(int quantity)
    {
        var inventory = new InventoryItem(10);
        var removed = inventory.TryRemoveStock(quantity);
        Assert.False(removed);
        Assert.Equal(10, inventory.Stock);
        
    }

    [Fact]
    public void Throw_For_Invalid_Initial_Stock_Or_Restock_Quantity()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new InventoryItem(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new InventoryItem(10).Restock(0));
    }
}