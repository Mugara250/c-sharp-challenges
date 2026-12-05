namespace c_sharp_challenges._03_11_2026;

public static class ShippingCalculator
{
    public static decimal CalculateShipping(
        decimal orderSubtotal,
        bool expressDelivery)
    {
        if (orderSubtotal < 0) throw new ArgumentOutOfRangeException();

        if (orderSubtotal < 50m)
        {
            if (expressDelivery)
            {
                return 5m + 8m;
            }

            return 5m;
        }

        if (expressDelivery)
        {
            return 8m;
        }

        return 0;
    }
}

/*1. The order subtotal cannot be negative. If it is, throw `ArgumentOutOfRangeException`.
2. Standard shipping costs `5.00` when the order subtotal is below `50.00`.
3. Standard shipping is free when the order subtotal is `50.00` or more.
4. Express delivery adds `8.00` to the applicable standard shipping fee.
5. Return the final shipping fee as a `decimal`. Do not modify the order subtotal.*/