using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class OwnerSuperMarket
{
    public int OwnerSuperMarketId { get; set; }

    public string OwnerSuperMarketName { get; set; } = null!;

    public string OwnerSuperMarketPhone { get; set; } = null!;

    public string? OwnerSuperMarketMail { get; set; }

    public virtual ICollection<ProductInSuperMarket> ProductInSuperMarkets { get; set; } = new List<ProductInSuperMarket>();
}
