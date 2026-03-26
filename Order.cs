using System;

namespace day_4;

public abstract class Order
{
    public string OrderNumber { get; set; }
    public List<Product> products { get; set; }

    public Order(string orderNumber, List<Product> products)
    {
        OrderNumber = orderNumber;
        this.products = products;
    }
    public abstract decimal CalculateTotal();

    public virtual decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            return total * 0.9m;
        }
        else
        {
            return total;
        }
    }

    public void PrintOrderInfo()
    {
        decimal total = CalculateTotal();
        System.Console.WriteLine(OrderNumber, total);
    }
}