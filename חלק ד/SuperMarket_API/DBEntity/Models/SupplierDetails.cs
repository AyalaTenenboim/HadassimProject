using System;
using System.Collections.Generic;

namespace DBEntity.Models;

public partial class SupplierDetails
{
    public int SupplierId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string SupplierPhoneNumber { get; set; } = null!;

    public string RepresentativeName { get; set; } = null!;

    public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>();

    public virtual ICollection<SuppliersProducts> SuppliersProducts { get; set; } = new List<SuppliersProducts>();
}
