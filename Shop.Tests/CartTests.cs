using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Tests
{
    public sealed class CartTests
    {
        [Fact]
        public void Remove_RecalculatesTotal()
        {
            var cart = new Cart();
            cart.Add(1, 120m);
            cart.Add(2, 80m);
            cart.Remove(1);
            Assert.Equal(80m, cart.Total);
        }
    }
}
