using c_sharp_challenges._15_12_2026;
using Xunit.Abstractions;

namespace c_sharp_challenges_tests;

public class OrderTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public OrderTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void Order_Creation_With_Pending_Status()
    {
        var order = new Order();
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void Changing_From_Pending_To_Confirmed_Return_True()
    {
        var order = new Order();
        Assert.True(order.TryChangeStatus(OrderStatus.Confirmed));
        Assert.Equal(OrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public void Changing_From_Pending_To_Shipped_Returns_False()
    {
        var order = new Order();
        Assert.False(order.TryChangeStatus(OrderStatus.Shipped));
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void Changing_From_Confirmed_To_Cancelled_Returns_True()
    {
        var order = new Order();
        order.TryChangeStatus(OrderStatus.Confirmed);
        Assert.True(order.TryChangeStatus(OrderStatus.Cancelled));
    }

    [Fact]
    public void Changing_From_Delivered_To_Cancelled_Returns_False()
    {
        var order = new Order();
        order.TryChangeStatus(OrderStatus.Confirmed);
        order.TryChangeStatus(OrderStatus.Shipped);
        order.TryChangeStatus(OrderStatus.Delivered);
        Assert.False(order.TryChangeStatus(OrderStatus.Cancelled));
    }
}