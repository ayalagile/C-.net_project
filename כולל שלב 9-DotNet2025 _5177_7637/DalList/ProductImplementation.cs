using DO;
using DalApi;

namespace Dal
{
    public class ProductImplementation : IProduct
    {
        public int Create(Product item)
        {
            Product temp = item with { _id = DataSource.Config.productNextNum };
            DataSource.products.Add(temp);
            return temp._id;
        }
 
        public void Delete(int id)
        {
            Product? temp = DataSource.products.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                DataSource.products.Remove(temp);
            else
                throw new IdNotExistDalExeption("מזהה לא קיים");
        }

        public Product? Read(int id)
        {
            Product? temp = DataSource.products.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                return temp;
            throw new IdNotExistDalExeption("מזהה לא קיים");
        }
        public Product? Read(Func<Product, bool>? filter)
        {
            return DataSource.products.FirstOrDefault(filter);
        }

        public List<Product?> ReadAll(Func<Product, bool>? filter = null)
        {
            if (filter == null)
                return new List<Product>(DataSource.products);
            return DataSource.products.Where(filter).ToList();
        }


        public void UpDate(Product item)
        {
            Delete(item._id);
            DataSource.products.Add(item);
        }
    }
}
