using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Dal
{
    internal class ProductImplementation:IProduct
    {
        readonly string productsXmlPath = @"..\xml\customers.xml";

        public int Create(Product item)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;

            if (productsList.FirstOrDefault(p => p._id == item._id) != null)
                throw new Exception("Product ID already exists");
            productsList.Add(item);

            using (StreamWriter sw = new StreamWriter(productsXmlPath))
                xmlSerializer.Serialize(sw, productsList);

            return item._id;
        }


        public void Delete(int id)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;

            var currentCustomer = productsList.FirstOrDefault(p => p._id == id);
            if (currentCustomer == null)
                throw new Exception("Product ID not exists");
            productsList.Remove(currentCustomer);

            using (StreamWriter sw = new StreamWriter(productsXmlPath))
                xmlSerializer.Serialize(sw, productsList);     
        }

        public Product? Read(int id)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;

            var currentCustomer = productsList.FirstOrDefault(p => p._id == id);
            if (currentCustomer == null)
                throw new IdNotExistDalExeption("מזהה לא קיים");
            return currentCustomer;
        }
        public Product? Read(Func<Product, bool>? filter)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;

            var currentCustomer = productsList.FirstOrDefault(filter);
            if (currentCustomer == null)
                throw new IdNotExistDalExeption("מזהה לא קיים");
            return currentCustomer;
        }

        public List<Product?> ReadAll(Func<Product, bool>? filter = null)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;
            if(filter != null)
                productsList = productsList.Where(filter).ToList();
            return productsList;
        }


        public void UpDate(Product item)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Product>));
            List<Product> productsList;

            using (StreamReader sr = new StreamReader(productsXmlPath))
                productsList = (List<Product>)xmlSerializer.Deserialize(sr)!;

            var currentCustomer = productsList.FirstOrDefault(p => p._id == item._id);
            if (currentCustomer != null)
                productsList.Remove(currentCustomer);
            productsList.Add(item);
           
            using (StreamWriter sw = new StreamWriter(productsXmlPath))
                xmlSerializer.Serialize(sw, productsList);
        }
    }
}
