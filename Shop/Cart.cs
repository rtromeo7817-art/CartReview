using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop;

public sealed class Cart
{
    private readonly Dictionary<int, decimal> items = new();

    public decimal Total { get; private set; }

    public void Add(int id, decimal price)
    {
        items[id] = price;
        Total = items.Values.Sum();
    }

    public void Remove(int id)
    {
        if (items.Remove(id))
        {
            Total = items.Values.Sum();
        }
    }
}
