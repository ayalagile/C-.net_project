using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Product
    {
        public int _id { get; set; }
        public string _productName { get; set; }
        public category? _category { get; set; }
        public double _price { get; set; }
        public int _quantity { get; set; }
        public list<SaleInProduct> sales { get; set; }


        public Prodact(int id, string productName, category? productCategory, double price, int amount, list<SaleInProduct> sales)
        {
            this._id = id;
            this._productName = productName;
            this._category = productCategory;
            this._price = price;
            this._quantity = amount;
            this.sales = sales;
        }
    }
}
