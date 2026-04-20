using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO
{
    public record Customer(int _id,string _customerName,string _adress,string _phone)
    {
        public Customer():this(1,"","","")
        {
            
        }
    }
}
