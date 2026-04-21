
namespace BO
{
    public class Sale
    {
        public int _id { get; set; }
        public int _productId { get; set; }
        public int _minCount { get; set; }
        public double _salePrice { get; set; }
        public bool memberClub { get; set; }
        public DateTime saleStart { get; set; }
        public DateTime? saleEnd { get; set; }

        public Sale(int id, int productId, int requiredAmount, double salePrice, bool onlyClub, DateTime beginSale, DateTime? endSale)
        {
            this._id = id;
            this._productId = productId;
            this._minCount = requiredAmount;
            this._salePrice = salePrice;
            this.memberClub = onlyClub;
            this.saleStart = beginSale;
            this.saleEnd = endSale;
        }
    }
}