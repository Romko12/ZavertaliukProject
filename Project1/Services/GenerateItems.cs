using Project1.Entities.shopItems;
using Project1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project1.Services
{
    public class GenerateItems
    {
        public static ShopItem GenerateItem(string name, int price, int value)
        {
            return new ShopItem(name, price, value);
        }
    }
}
