using DO;
using DalApi;
using System.Runtime.CompilerServices;
namespace DalTest;

public static class Initialization
{
    private  static IDal s_dal;



    private static void CreatProduct()
    {
        s_dal.product.Create(new Product(1112, "A", Category.A, 100, 40));
        s_dal.product.Create(new Product(1113, "B", Category.B, 200, 10));
        s_dal.product.Create(new Product(1114, "C", Category.C, 300, 10));
        s_dal.product.Create(new Product(1115, "D", Category.D, 400, 50));
        s_dal.product.Create(new Product(1116, "E", Category.E, 500, 20));
    }

    private static void CreatCustomer()
    {
        s_dal.customer.Create(new Customer(1231, "Shira", "Htamar", "089297340"));
        s_dal.customer.Create(new Customer(1232, "Chavi", "Rashbi", "0527635012"));
        s_dal.customer.Create(new Customer(1233, "Sara", "Rambam", "089760169"));
        s_dal.customer.Create(new Customer(1234, "Tamar", "Hzait", "0534104310"));
        s_dal.customer.Create(new Customer(1235, "Lea", "Hazon Eish", "0527646008"));
    }

    private static void CreatSale()
    {
        s_dal.sale.Create(new Sale(0, 1000, 0, 300, true, DateTime.Now, new DateTime(2026, 6, 07)));
        s_dal.sale.Create(new Sale(0, 1001, 1, 470, false, DateTime.Now, new DateTime(2026, 2, 12)));
        s_dal.sale.Create(new Sale(0, 1002, 0, 560, true, DateTime.Now, new DateTime(2026, 7, 12)));
        s_dal.sale.Create(new Sale(0, 1003, 2, 790, false, DateTime.Now, new DateTime(2026, 1, 15)));
        s_dal.sale.Create(new Sale(0, 1004, 1, 860, true, DateTime.Now, new DateTime(2026, 6, 02)));
    }

    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;
        CreatCustomer();
        CreatProduct();
        CreatSale();
    }
}
