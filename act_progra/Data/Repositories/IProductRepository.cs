using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using act_progra.Domain;

namespace act_progra.Data.Repositories
{
    public interface IProductRepository
    {
        List<Products> GetAll();
        Products GetById(int id);
        bool Save(Products products);
        bool Delete(int id);
    }
}
