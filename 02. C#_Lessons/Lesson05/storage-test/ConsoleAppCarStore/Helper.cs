using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppCarStore
{
    internal class Helper
    {
        static public string ReadMarka()
        {
        l1:
            Console.Write($"Marka: ");
            string marka = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(marka))
            {
                goto l1;
            }

            return marka;
        }
    }
}
