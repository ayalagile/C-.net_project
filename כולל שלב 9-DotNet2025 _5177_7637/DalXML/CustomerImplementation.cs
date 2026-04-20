using DalApi;
using DO;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dal
{
    internal class CustomerImplementation : ICustomer
    {

        readonly string customersXmlPath = @"..\xml\customers.xml";
        public int Create(Customer item)
        {
            XElement customersRoot = XElement.Load(customersXmlPath);
            XElement? exists = customersRoot.Elements("Customer")
                            .FirstOrDefault(c => (int)c.Element("Id") == item._id);
            if (exists == null)
            {
                XElement customerElem = new XElement("Customer",
                    new XElement("Id", item._id),
                    new XElement("CustomerName", item._customerName),
                    new XElement("Adress", item._adress),
                    new XElement("Phone", item._phone));
                customersRoot.Add(customerElem);
                customersRoot.Save(customersXmlPath);
            }
            else
                throw new IdNotExistDalExeption("id exsist");
            return item._id;
        }

        public void Delete(int id)
        {
            XElement customersRoot = XElement.Load(customersXmlPath);
            XElement? s = customersRoot.Elements("Customer")
                            .FirstOrDefault(c => (int)c.Element("Id") == id);
            if (s != null)
            {
                s.Remove();
                customersRoot.Save(customersXmlPath);
            }
            else
                throw new IdNotExistDalExeption("id not exsist");
        }


        public Customer? Read(int id)
        {
            XElement customersRoot = XElement.Load(customersXmlPath);
            XElement? s = customersRoot.Elements("Customer")
                .FirstOrDefault(c => (int)c.Element("Id") == id);

            if (s == null)
                throw new IdNotExistDalExeption("customer not found");
            return new Customer(
                (int)s.Element("Id"),
                (string)s.Element("CustomerName"),
                (string)s.Element("Adress"),
                (string)s.Element("Phone"));
        }

        public Customer? Read(Func<Customer, bool>? filter)
        {
            XElement customersRoot = XElement.Load(customersXmlPath);

            if (filter == null)
                return null;
            return customersRoot.Elements("Customer")
                .Select(s => new Customer(
                (int)s.Element("Id"),
                (string)s.Element("CustomerName"),
                (string)s.Element("Adress"),
                (string)s.Element("Phone")))
                .FirstOrDefault(filter);

        }


        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            XElement customersRoot = XElement.Load(customersXmlPath);

            var allCustomers = customersRoot.Elements("Customer").Select(s => new Customer(
                (int)s.Element("Id")!,
                (string)s.Element("CustomerName")!,
                (string)s.Element("Adress")!,
                (string)s.Element("Phone")!
                ));

            if (filter == null)
                return allCustomers.Cast<Customer?>().ToList();

            return allCustomers.Where(filter).Cast<Customer?>().ToList();
        }


        public void UpDate(Customer item)
        {
            Delete(item._id);
            XElement customersRoot = XElement.Load(customersXmlPath);
            XElement customerElem = new XElement("Customer",
                new XElement("Id", item._id),
                new XElement("CustomerName", item._customerName),
                new XElement("Adress", item._adress),
                new XElement("Phone", item._phone)
                );
            customersRoot.Add(customerElem);
            customersRoot.Save(customersXmlPath);
        }
    }
}
