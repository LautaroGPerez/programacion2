using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act_progra.Domain
{
    public class BillDetail
    {
        public int Id { get; set; }
        public Bill BillId { get; set; }
        public Products ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
