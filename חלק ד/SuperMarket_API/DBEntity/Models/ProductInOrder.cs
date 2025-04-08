using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class ProductInOrder
{
    public int ProductInOrderId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int ProductAmount { get; set; }

    public virtual Orders Order { get; set; } = null!;

    public virtual ProductDetails Product { get; set; } = null!;
}
