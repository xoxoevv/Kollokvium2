using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kollokvium2
{
     public class Equipment
    {
        public string Type { get; set; }
        public string Brand { get; set; }
        public int Quantity { get; set; }

        public Equipment(string type, string brand, int quantity)
        {
            Type = type;
            Brand = brand;
            Quantity = quantity;
        }

        public string GetInfo()
        {
            return $"{Type} | {Brand} | Доступно: {Quantity}";
        }
    }
}
