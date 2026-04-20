using DO;
using DalApi;

namespace Dal
{
    public class SaleImplementation : ISale
    {
        public int Create(Sale item)
        {
            Sale temp1 = item with { _id = DataSource.Config.saleNextNum };
            DataSource.sales.Add(temp1);

            return temp1._id;

        }

        public void Delete(int id)
        {
            Sale? temp = DataSource.sales.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                DataSource.sales.Remove(temp);
            else
                throw new IdNotExistDalExeption("מזהה לא קיים");
        }

        public Sale? Read(int id)
        {
            Sale? temp = DataSource.sales.FirstOrDefault((pro) => pro._id == id);
            if (temp != null)
                return temp;
            throw new IdNotExistDalExeption("מזהה לא קיים");
        }
        public Sale? Read(Func<Sale, bool>? filter)
        {
            return DataSource.sales.FirstOrDefault(filter);
        }

        public List<Sale?> ReadAll(Func<Sale, bool>? filter = null)
        {
            if (filter == null)
                return new List<Sale>(DataSource.sales);
            return DataSource.sales.Where(filter).ToList();
        }


        public void UpDate(Sale item)
        {
            Delete(item._id);
            DataSource.sales.Add(item);
        }
    }
}
