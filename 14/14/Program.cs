using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3;
            Console.WriteLine("Digite O Primeiro Numero :");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite O Segundo Numero");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite O Terceiro Numero");
            n3 = int.Parse(Console.ReadLine());
            if (n1 > n2 && n1 > n3)
            {
                Console.WriteLine("O Maior Numero é:" + n1);
            }

            else if (n2 > n1 && n2 > n3)
            {
                Console.WriteLine("O Maior Numero é: " + n2);
            }
            else if (n3 > n1 && n3 > n2)
            {
                Console.WriteLine("O Maior Numero é:" + n3);
            }
    }
        }
    }
