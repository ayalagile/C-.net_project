using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO
{
    public record Sale(int _id,int _productId, int _minCount,int _salePrice, bool memberClub,DateTime saleStart, DateTime saleEnd)
    {

        public Sale():this(0,0,0,0,false,DateTime.Now, DateTime.Now)
        {
            
        }
    }
}
