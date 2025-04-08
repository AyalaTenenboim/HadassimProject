using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SupplierDetailsDTO
    {
        public int SupplierId { get; set; }

        public string CompanyName { get; set; } = null!;

        public string SupplierName { get; set; } = null!;

        public string SupplierPhoneNumber { get; set; } = null!;

        public string RepresentativeName { get; set; } = null!;

    }
}
