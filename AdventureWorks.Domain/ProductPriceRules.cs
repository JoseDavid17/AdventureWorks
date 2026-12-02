using System;
using System.Collections.Generic;
using System.Text;

namespace AdventureWorks.Domain
{
    public class ProductPriceRules
    {
        public const decimal MaxListPrice = 922_337_203_685_477.5807m;
        public const int MaxDecimalPlaces = 4;


        public static bool IsValidListPrice(decimal price)
        {
            return price >= 0m
                && price <= MaxListPrice
                && decimal.Round(price, MaxDecimalPlaces) == price;
        }
    }
}
