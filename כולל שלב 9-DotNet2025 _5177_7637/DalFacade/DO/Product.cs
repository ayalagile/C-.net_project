using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO
{
    public record Product(int _id, string _productName,Category _category, double _price,int? _quantity)
    {
        public Product() : this(1, "", Category.A, 0.0, 0)
        {
            
        }

    }
}
