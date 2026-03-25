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
            dobro = numero * 3;
            Console.WriteLine("O tripo do seu numero " + numero + " e " + dobro);

        }
    }
}
