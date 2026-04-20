

using DalApi;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DalTest")]


namespace Dal
{
    internal sealed class DalXML : IDal
    {
        public IProduct product => new ProductImplementation();
        public ISale sale => new SaleImplementation();
        public ICustomer customer => new CustomerImplementation();


        private static readonly DalXML instance = new DalXML();

        public static DalXML Instance { get { return instance; } }
        private DalXML() 
        { 
        
        }
    }
}
