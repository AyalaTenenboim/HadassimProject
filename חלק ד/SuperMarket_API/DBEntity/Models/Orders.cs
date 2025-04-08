using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class Orders
{
    public int OrderId { get; set; }

    public int SupplierId { get; set; }

    public DateTime? DateOrder { get; set; }

    public String StatusOrder { get; set; } = null!;

    public virtual ICollection<ProductInOrder> ProductInOrders { get; set; } = new List<ProductInOrder>();

    public virtual SupplierDetails Supplier { get; set; } = null!;
}
