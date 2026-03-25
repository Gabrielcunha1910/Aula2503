using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numero, dobro;
            Console.WriteLine("Escreva seu primeiro numero");
            numero = int.Parse(Console.ReadLine());
            dobro = numero * 2;
            Console.WriteLine("O dobro do seu numero " + numero + " e " + dobro);

        }
    }
}
