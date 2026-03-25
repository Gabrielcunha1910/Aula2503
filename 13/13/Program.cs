using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2;
            Console.WriteLine("digite o primeiro: ");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o segundo numero");
            n2 = int.Parse(Console.ReadLine());
            if (n1 > n2)
            {
                Console.WriteLine("o maior numero e:" + n1);
            }
            else if (n1 < n2) 
            {
                Console.WriteLine("o maior numero e: " + n2);
                    }

        }
    }
}
