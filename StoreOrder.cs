using System;

namespace day_4;

public class StoreOrder : Order
{
    public StoreOrder(string orderNumber, List<Product> products) : base(orderNumber, products)
    {
    }

    public override decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var product in products)
        {
            total += product.Price * product.Quantity;
        }
        return total;
    }
}
