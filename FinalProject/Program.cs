// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace FSMS
{
    class Program
    {
        public class MenuItem
        {
            public string _ID { set; get; }
            public string _Name { set; get; }
            public decimal _Price { set; get; }


        }

        public class FoodItem : MenuItem
        {
            private int _PrepareTimes;
        }

        public class DrinkItem : MenuItem
        {

        }


        static void Main(string[] args)
        {

        }
    }
}

