
using System;

namespace PricingLibrary;

public static class PriceCalculator
{
    public static decimal Total(decimal price, int quantity)
    {
        if (price < 0 || quantity < 0)
        {
            throw new ArgumentOutOfRangeException();
        }

        return price * quantity;
    }
}

