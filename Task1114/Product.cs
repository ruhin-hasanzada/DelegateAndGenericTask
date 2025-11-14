using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1114
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price{ get; set; }

        public  delegate bool ProductFilter(Product product);

        public Product(int id, string name, int price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public static List<Product> FilterProduct( List<Product> products , ProductFilter filter)
        {
            List<Product> filtredProducts = new List<Product>();

            foreach (var item in products)
            {
                if(filter(item))
                {
                    filtredProducts.Add(item);
                }
            }

            return filtredProducts;
        }

       


        
    }
}
