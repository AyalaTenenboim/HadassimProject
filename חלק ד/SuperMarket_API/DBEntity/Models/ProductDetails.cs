using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class ProductDetails
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal ProductPrice { get; set; }

    public int ProductMinAmount { get; set; }

    public virtual ICollection<ProductInOrder> ProductInOrders { get; set; } = new List<ProductInOrder>();

    public virtual ICollection<ProductInSuperMarket> ProductInSuperMarkets { get; set; } = new List<ProductInSuperMarket>();

    public virtual ICollection<SuppliersProducts> SuppliersProducts { get; set; } = new List<SuppliersProducts>();
}
