using Dal;
using DalApi;
using DalTest;
using DO;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace DalTest
{
    
    
    internal class Program
    {
        private static IDal s_dal = Dal.DalXML.Instance;

        private static Customer AskCustomer()
        {
            Console.WriteLine("insert id");
            int _id = int.Parse(Console.ReadLine());
            Console.WriteLine("insert customerName");
            string _customerName = Console.ReadLine();
            Console.WriteLine("insert adress");
            string _adress = Console.ReadLine();
            Console.WriteLine("insert phone");
            string _phone = Console.ReadLine();
            return new Customer(_id, _customerName, _adress, _phone);
        }

        private static Product AskProduct()
        {
            Console.WriteLine("insert id");
            int _id = int.Parse(Console.ReadLine());
            Console.WriteLine("insert productName");
            string _productName = Console.ReadLine();
            Console.WriteLine("insert category");
            Category _category = Category.A;
            Console.WriteLine("insert price");
            int _price = int.Parse(Console.ReadLine());
            Console.WriteLine("insert quantity");
            int _quantity = int.Parse(Console.ReadLine());

            return new Product(_id, _productName, _category, _price, _quantity);
        }

        private static Sale AskSale()
        {
            Console.WriteLine("insert id");
            int _id = int.Parse(Console.ReadLine());
            Console.WriteLine("insert productId");
            int _productId = int.Parse(Console.ReadLine());
            Console.WriteLine("insert minCount");
            int _minCount = int.Parse(Console.ReadLine());
            Console.WriteLine("insert salePrice");
            int _salePrice = int.Parse(Console.ReadLine());
            Console.WriteLine("insert memberClub");
            bool memberClub = bool.Parse(Console.ReadLine());
            Console.WriteLine("insert saleStart");
            DateTime saleStart = DateTime.Now;
            Console.WriteLine("insert saleEnd");
            DateTime saleEnd = DateTime.Now.AddMonths(1);

            return new Sale(_id, _productId, _minCount, _salePrice, memberClub, saleStart, saleEnd);
        }

        private static void CustomerCreate()
        {
            Customer customer = AskCustomer();
            s_dal.customer.Create(customer);
        }

        private static void ProductCreate()
        {
            Product product = AskProduct();
            s_dal.product.Create(product);
        }

        private static void SaleCreate()
        {
            Sale sale = AskSale();
            s_dal.sale.Create(sale);
        }

        private static void CustomerUpdate()
        {
            Customer customer = AskCustomer();
            s_dal.customer.UpDate(customer);
        }

        private static void ProductUpdate()
        {
            Product product = AskProduct();
            s_dal.product.UpDate(product);
        }

        private static void SaleUpdate()
        {
            Sale sale = AskSale();
            s_dal.sale.UpDate(sale);
        }
        private static void Delete<T>(ICrud<T> crud)
        {
            Console.WriteLine("insert id");
            int id = int.Parse(Console.ReadLine());
            crud.Delete(id);
        }

        private static void Read<T>(ICrud<T> crud)
        {
            Console.WriteLine("insert id");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine(crud.Read(id));
        }

        private static void ReadAll<T>(ICrud<T> crud)
        {
            List<T> lc = crud.ReadAll();
            foreach (T c in lc)
            {
                Console.WriteLine(c);
            }
        }

        //הדפסת התפריט הראשי והחזרת הערך הנבחר
        private static int ShowMainMenu()
        {
            Console.WriteLine("Main Menu:");
            Console.WriteLine("customer - 1");
            Console.WriteLine("product - 2");
            Console.WriteLine("sale - 3");
            Console.WriteLine("Exite - 4");
            int num = int.Parse(Console.ReadLine());

            while (num < 0 && num > 5)
            {
                Console.WriteLine("press again");
                num = int.Parse(Console.ReadLine());
            }
            return num;
        }

        //הדפסת תפריט הפעולות האפשריות והחזרת הערך הנבחר
        private static int ShowSubMenu()
        {
            Console.WriteLine("Sub Menu:");
            Console.WriteLine("create - 1");
            Console.WriteLine("read - 2");
            Console.WriteLine("readAll - 3");
            Console.WriteLine("update - 4");
            Console.WriteLine("delete - 5");
            Console.WriteLine("any key to exit");
            int num = int.Parse(Console.ReadLine());
            return num;
        }


        private static void DoTheAction(int type, int crud)
        {
            switch (type)
            {
                case 1://customer
                    switch (crud)
                    {
                        case 1:CustomerCreate(); break;
                        case 2:Read(s_dal.customer); break;
                        case 3:ReadAll(s_dal.customer); break;
                        case 4:CustomerUpdate(); break;
                        case 5:Delete(s_dal.customer); break;
                        default:break;
                    }
                    break;
                case 2://product
                    switch(crud)
                    {
                        case 1: ProductCreate(); break;
                        case 2: Read(s_dal.product); break;
                        case 3: ReadAll((s_dal.product)); break;
                        case 4: ProductUpdate(); break;
                        case 5: Delete((s_dal.product)); break;
                        default: break;
                    }
                    break;
                case 3://sale
                    switch (crud)
                    {
                        case 1: SaleCreate(); break;
                        case 2: Read(s_dal.sale); break;
                        case 3: ReadAll(s_dal.sale); break;
                        case 4: SaleUpdate(); break;
                        case 5: Delete(s_dal.sale); break;
                        default: break;
                    }
                    break;
                case 4:
                    break;

            }
        }
        static void Main(string[] args)
        {
            try
            {
                Initialization.Initialize(s_dal);
                DoTheAction(ShowMainMenu(), ShowSubMenu());
            }
            catch(Exception ex) 
            {
                Console.WriteLine($"שגיאה: {ex.Message}");
            }    
        }
    }
}
