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
    public class ProductRepository : IProductRepository
    {
        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Products> GetAll()
        {
            List<Products> products = new List<Products>();
            var dt = DataHelper.GetInstance().ExecuteSPQuery("sp_Articulos_GetAll");
            foreach(DataRow row in dt.Rows)
            {
                Products p = new Products();
                p.Id = (int)row["cod_articulo"];
                p.Name = (string)row["nombre"];
                p.Price = (decimal)row["precio"];
                products.Add(p);
            }
            return products;
        }

        public Products GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Save(Products products)
        {
            throw new NotImplementedException();
        }
    }
}
