using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class OwnerSuperMarketDTO
    {
        public int OwnerSuperMarketId { get; set; }

        public string OwnerSuperMarketName { get; set; } = null!;

        public string OwnerSuperMarketPhone { get; set; } = null!;

        public string? OwnerSuperMarketMail { get; set; }
    }
}
