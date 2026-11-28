using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shop;
using Xunit;

public sealed class ProductNameTests
{
    [Fact]
    public void Normalize_TrimsOuterSpaces()
    {
        Assert.Equal("Смесь цементная",
            ProductName.Normalize("  Смесь цементная  "));
    }
}
