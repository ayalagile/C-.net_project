using DO;
namespace Dal;

internal static class DataSource
{

    internal static List<Sale?> sales = new();
    internal static List<Product?> products = new();
    internal static List<Customer?> customers = new();

    internal static class Config
    {
        internal const int saleRunNum = 100;
        private static int saleNumber = saleRunNum;
        public static int saleNextNum { get { return saleNumber++; } }


        internal const int productRunNum = 100;
        private static int productNumber = productRunNum;
        public static int productNextNum { get { return productNumber++; } }
    }

}
