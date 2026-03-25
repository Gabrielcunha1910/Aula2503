using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero;
            Console.WriteLine("escreva seu numero");
            numero = int.Parse(Console.ReadLine());
            if (numero > 0)Console.WriteLine("Seu numero e positvo");
            if (numero < 0) Console.WriteLine("Seu numero e negativo");
            if (numero == 0) Console.WriteLine("Seu numero nulo");


        }
    }
}
