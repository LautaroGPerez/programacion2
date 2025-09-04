using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using act_progra.Domain;

namespace act_progra.Data.Repositories
{
    internal interface IPaymentMethodRepository
    {
        List<PaymentMethod> GetAll();
        PaymentMethod GetById(int id);
        bool Save(PaymentMethod paymentMethod);
        bool Delete(int id);
    }
}
