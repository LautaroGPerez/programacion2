using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace act_progra.Domain
{
    public class Bill
    {
        public int id { get; set; }
        public DateTime Date { get; set; }
        public PaymentMethod PaymentMethodeId { get; set; }
        public string client { get; set; }
    }
}
