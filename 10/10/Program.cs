using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idadeatual, idadefutura;
            Console.WriteLine("Digite sua idade atual: ");
            idadeatual = int.Parse(Console.ReadLine());
            idadefutura = idadeatual + 10;
            Console.WriteLine("Daqui a 10 anos, voce tera: " + idadefutura + " anos");

        }
    }
}
