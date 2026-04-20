using DO;
using DalApi;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Security.Cryptography;

namespace Dal
{
    public class CustomerImplementation : ICustomer
    {
        public int Create(Customer item)
        {
            Customer? temp = DataSource.customers.FirstOrDefault((pro )=> pro._id == item._id);
            if (temp == null)     
            {
                DataSource.customers.Add(item);
                temp = item;
            }
            else
                throw new IdNotExistDalExeption("id exsist");
            return temp._id;
        }

        public void Delete(int id)
        {
            Customer? temp = DataSource.customers.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                DataSource.customers.Remove(temp);
            else
                throw new IdNotExistDalExeption("id not exsist");
        }


        public Customer? Read(int id)
        {
            Customer? temp = DataSource.customers.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                return temp;
            throw new IdNotExistDalExeption("customer not found");
        }
        public Customer? Read(Func<Customer, bool>? filter)
        {
           return  DataSource.customers.FirstOrDefault(filter);
        }


        public List<Customer?> ReadAll(Func<Customer, bool>? filter = null)
        {
            if (filter == null)
                return new List<Customer>(DataSource.customers);
            return DataSource.customers.Where(filter).ToList();
        }


        public void UpDate(Customer item)
        {
            Delete(item._id);   
            DataSource.customers.Add(item);
        }
    }
}
