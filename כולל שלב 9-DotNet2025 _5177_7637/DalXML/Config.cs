using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DalXML
{
    internal static class Config
    {
        private static string dataConfigName = "data-config";
        public static int ProductNum { get => GetAndIncreaseNextId("ProductNum"); }
        public static int SaleNum { get => GetAndIncreaseNextId("SaleNum"); }


        private static int GetAndIncreaseNextId(string elementName)
        {
            XElement root = XElement.Load($@"..\xml\{dataConfigName}.xml");
            int id = int.Parse(root.Element(elementName).Value);
            root.Element(elementName).SetValue(id + 1);
            return id;
        }
    }
}
