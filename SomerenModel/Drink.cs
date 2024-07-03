using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomerenModel
{
    public class Drink
    {
        public int ID { get; set; }
        public String Name { get; set; }
        public int Tax { get; set; }    //alcoholic(21%) or non alcoholic (9%)
        public int Price { get; set; }
        public int Quantity { get; set; }
    }
}
