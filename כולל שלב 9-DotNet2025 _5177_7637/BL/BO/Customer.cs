using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Customer
    {
        public int _id { get; set; }
        public string _customerName { get; set; }
        public string? _adress { get; set; }
        public int _phone { get; set; }


        public Castumer(int id, string name, string? adress, int phone)
        {
            this._id = id;
            this._customerName = name;
            this._adress = adress;
            this._phone = phone;
        }
    }
}
