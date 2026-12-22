using c_sharp_challenges._03_11_2026;

namespace c_sharp_challenges_tests;

public class ShippingCalculatorTests
{
    [Theory]
    [InlineData(30, false)]
    [InlineData(50, false)]
    [InlineData(30, true)]
    [InlineData(50, true)]
    public void Returns_Expected_Shipping_Cost_For_Valid_Order_Sub_Total(decimal orderSubtotal, bool expressDelivery)
    {
        if (orderSubtotal == 30 && !expressDelivery)
        {
            Assert.Equal(5m, ShippingCalculator.CalculateShipping(orderSubtotal, expressDelivery));
        }
        
        if (orderSubtotal == 50 && !expressDelivery)
        {
            Assert.Equal(0, ShippingCalculator.CalculateShipping(orderSubtotal, expressDelivery));
        }
        
        if (orderSubtotal == 30 && expressDelivery)
        {
            Assert.Equal(13m, ShippingCalculator.CalculateShipping(orderSubtotal, expressDelivery));
        }
        
        if (orderSubtotal == 50 && expressDelivery)
        {
            Assert.Equal(8m, ShippingCalculator.CalculateShipping(orderSubtotal, expressDelivery));
        }
        
    }

    [Fact]
    public void Throws_For_Invalid_Order_Sub_Total()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ShippingCalculator.CalculateShipping(-10, false));
    }
}