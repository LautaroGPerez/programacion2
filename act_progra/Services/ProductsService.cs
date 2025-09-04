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
    public class ProductsService
    {
        IProductRepository _ProductRepository;
        public ProductsService()
        {
             _ProductRepository = new ProductRepository();
        }

        public List<Products> GetProducts()
        { 
            return _ProductRepository.GetAll();
        }
    }
}
