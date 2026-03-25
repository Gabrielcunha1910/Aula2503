using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int energia;
            Console.WriteLine("Digite Seu Numero");
            energia = int.Parse(Console.ReadLine());
            if (energia > 100)
            {
                Console.WriteLine("Seu numero e maior que 100");
            }
            else 
                {
                Console.WriteLine("Seu numero e menor que 100");
            }
        }
    }
}
