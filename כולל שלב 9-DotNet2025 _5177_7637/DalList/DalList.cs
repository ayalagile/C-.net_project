using DalApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    internal sealed class DalList : IDal
    {
        private readonly DalList instance = new DalList();
        public static DalList Instance { get { return instance; } }
        private DalList() 
        {

        }
        public IProduct product => new ProductImplementation();
        public ISale sale => new SaleImplementation();
        public ICustomer customer => new CustomerImplementation();

      

    }
}
