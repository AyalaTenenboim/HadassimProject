using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public enum StatusType
    {
        בהמתנה,
        בתהליך,
        הושלמה
    }
    public class OrdersDTO
    {
        public int OrderId { get; set; }

        public int SupplierId { get; set; }

        public DateTime? DateOrder { get; set; }

        public StatusType StatusOrder { get; set; }
    }
}
