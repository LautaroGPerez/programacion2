using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using act_progra.Data.Repositories;
using act_progra.Domain;

namespace act_progra.Data.Implements
{
    public class PaymentMethodRepository : IPaymentMethodRepository
    {
        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<PaymentMethod> GetAll()
        {
            List<PaymentMethod> paymentMethods = new List<PaymentMethod>();
            var dt = DataHelper.GetInstance().ExecuteSPQuery("sp_FormasPago_GetAll");
            foreach (DataRow row in dt.Rows)
            {
                PaymentMethod pm = new PaymentMethod();
                pm.Id = (int)row["cod_fp"];
                pm.Name = (string)row["nombre"];
                paymentMethods.Add(pm);
            }
            return paymentMethods;
        }

        public PaymentMethod GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(PaymentMethod paymentMethod)
        {
            throw new NotImplementedException();
        }
    }
}
