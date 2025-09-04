using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using act_progra.Data.Implements;
using act_progra.Data.Repositories;
using act_progra.Domain;

namespace act_progra.Services
{
    public class PaymentMethodsService
    {
        IPaymentMethodRepository _PaymentMethodRepository;

        public PaymentMethodsService()
        {
            _PaymentMethodRepository = new PaymentMethodRepository();
        }

        public List<PaymentMethod> GetPaymentMethods()
        {
            return _PaymentMethodRepository.GetAll();
        }
    }
}
