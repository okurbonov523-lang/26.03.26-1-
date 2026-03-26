using System;

namespace day_4;

class OnlineOrder : Order
{
    public OnlineOrder(string orderNumber, List<Product> products) : base(orderNumber, products)
    {
    }

    public override decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var product in products)
        {
            total += product.Price * product.Quantity;
        }
        return total = 5m;
    }
        public virtual decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            return total * 0.85m;
        }
        else
        {
            return total * 0.9m;
        }
    }
}
