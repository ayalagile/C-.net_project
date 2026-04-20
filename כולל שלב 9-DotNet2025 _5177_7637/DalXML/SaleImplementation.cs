using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Dal
{
    internal class SaleImplementation:ISale
    {
        readonly string salesXmlPath = @"..\xml\sales.xml";

        public int Create(Sale item)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> saleList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                saleList = (List<Sale>)xmlSerializer.Deserialize(sr)!;

            if (saleList.FirstOrDefault(p => p._id == item._id) != null)
                throw new Exception("Sale ID already exists");
            saleList.Add(item);

            using (StreamWriter sw = new StreamWriter(salesXmlPath))
                xmlSerializer.Serialize(sw, saleList);

            return item._id;
        }


        public void Delete(int id)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> saleList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                saleList = (List<Sale>)xmlSerializer.Deserialize(sr)!;

            var currentSale = saleList.FirstOrDefault(p => p._id == id);
            if (currentSale == null)
                throw new Exception("Sale ID not exists");
            saleList.Remove(currentSale);

            using (StreamWriter sw = new StreamWriter(salesXmlPath))
                xmlSerializer.Serialize(sw, saleList);
        }

        public Sale? Read(int id)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> salesList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                salesList = (List<Sale>)xmlSerializer.Deserialize(sr)!;

            var currentSale = salesList.FirstOrDefault(p => p._id == id);
            if (currentSale == null)
                throw new IdNotExistDalExeption("מזהה לא קיים");
            return currentSale;
        }
        public Sale? Read(Func<Sale, bool>? filter)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> salesList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                salesList = (List<Sale>)xmlSerializer.Deserialize(sr)!;

            var currentSale = salesList.FirstOrDefault(filter);
            if (currentSale == null)
                throw new IdNotExistDalExeption("מזהה לא קיים");
            return currentSale;
        }

        public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> salesList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                salesList = (List<Sale>)xmlSerializer.Deserialize(sr)!;
            if (filter != null)
                salesList = salesList.Where(filter).ToList();
            return salesList;
        }


        public void UpDate(Sale item)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Sale>));
            List<Sale> salesList;

            using (StreamReader sr = new StreamReader(salesXmlPath))
                salesList = (List<Sale>)xmlSerializer.Deserialize(sr)!;

            var currentSale = salesList.FirstOrDefault(p => p._id == item._id);
            if (currentSale != null)
                salesList.Remove(currentSale);
            Create(item);

            using (StreamWriter sw = new StreamWriter(salesXmlPath))
                xmlSerializer.Serialize(sw, salesList);
        }
    }
}
