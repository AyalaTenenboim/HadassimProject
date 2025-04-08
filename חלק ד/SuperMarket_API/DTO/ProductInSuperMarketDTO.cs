using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class ProductInSuperMarketDTO
    {
        public int ProductInSuperMarketId { get; set; }

        public string ProductName { get; set; } = null!;

        public int ProductMinAmount { get; set; }

        public int ProductAmount { get; set; }

    }
}
