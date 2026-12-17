using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCarStore
{
    internal class Car
    {
        public string model;
        public string marka;
        public int year;

        public override string ToString()
        {
            return $"{marka} {model} {year}";
        }
    }
}
