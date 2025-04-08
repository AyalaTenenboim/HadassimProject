using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SuppliersProductsDTO
    {
        public int SuppliersProductsId { get; set; }

        public int ProductId { get; set; }

        public int SupplierId { get; set; }

        //public List<ProductDetailsDTO> Products { get; set; } = new List<ProductDetailsDTO>();
    }
}
