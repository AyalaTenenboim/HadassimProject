using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class ProductInSuperMarket
{
    public int ProductInSuperMarketId { get; set; }

    public string ProductName { get; set; } = null!;

    public int ProductMinAmount { get; set; }

    public int ProductAmount { get; set; }

}
