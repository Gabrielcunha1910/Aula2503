using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, n3, n4, n5, menor;

            Console.Write("Insira o primeiro numero: ");
            n1 = double.Parse(Console.ReadLine());

            Console.Write("Insira o segundo numero: ");
            n2 = double.Parse(Console.ReadLine());

            Console.Write("Insira o terceiro numero: ");
            n3 = double.Parse(Console.ReadLine());

            Console.Write("Insira o quarto numero: ");
            n4 = double.Parse(Console.ReadLine());

            Console.Write("Insira o quinto numero: ");
            n5 = double.Parse(Console.ReadLine());

            menor = n1;

            if (n2 < menor) menor = n2;
            if (n3 < menor) menor = n3;
            if (n4 < menor) menor = n4;
            if (n5 < menor) menor = n5;

            Console.WriteLine(menor + " é o menor");
        }
    }
}
