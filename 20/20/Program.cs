using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double n1, n2, n3, n4, n5, maior;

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

            maior = n1;

            if (n2 > maior) maior = n2;
            if (n3 > maior) maior = n3;
            if (n4 > maior) maior = n4;
            if (n5 > maior) maior = n5;

            Console.WriteLine(maior + " é o maior");

        }
        }
    }

