using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class DalList : IDal
    {
        public IProduct product => new ProductImplementation();
        public ISale sale => new SaleImplementation();
        public ICustomer customer => new CustomerImplementation();

      

    }
}
