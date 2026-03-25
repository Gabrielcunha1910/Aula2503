using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Km, litros, consumo;
            Console.WriteLine("digite a distancia total percorrida (km): ");
            Km = int.Parse(Console.ReadLine());
            Console.WriteLine("digite o total de litros e combustiveis consumidos : ");
            litros = int.Parse(Console.ReadLine());
            if (litros > 0)
            {
                consumo = Km / litros;
                Console.WriteLine("O consumo médio do carro é:" + consumo + "km/l");
            }

            else
            {
                Console.WriteLine("Erro: A quantidade de litros deve ser maior que zero.");
            }
        }
    }
}