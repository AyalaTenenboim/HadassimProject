using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class SuppliersProducts
{
    public int SuppliersProductsId { get; set; }

    public int ProductId { get; set; }

    public int SupplierId { get; set; }

    public virtual ProductDetails Product { get; set; } = null!;

    public virtual SupplierDetails Supplier { get; set; } = null!;
}
