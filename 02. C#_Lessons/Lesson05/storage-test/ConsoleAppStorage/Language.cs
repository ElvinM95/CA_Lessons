using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppStorage
{
    internal class Language
    {
        public string name;
        public string description;

        public override string ToString()
        {
            return $"Name: {name},\n Description: {description}";
        }
    }
}
