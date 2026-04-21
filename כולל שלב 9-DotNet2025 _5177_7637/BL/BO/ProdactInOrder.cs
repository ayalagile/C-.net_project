
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.BO
{
    public class ProductInOrder
    {
        public int id { get; set; }
        public string productName { get; set; }
        public double minPrice { get; set; }
        public int amount { get; set; }
        public List<SaleInProdact> saleList { get; set; }
        public double finalPrice { get; set; }
       // public override string ToString() => this.ToStringProperty();
        public ProductInOrder(int id, string name, double basePrice, int amount, List<SaleInProdact> saleList, double finalPrice)
        {
            this.id = id;
            this.productName = name;
            this.minPrice = basePrice;
            this.amount = amount;
            this.saleList = saleList;
            this.finalPrice = finalPrice;
        }
    }
}
