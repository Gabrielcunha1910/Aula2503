using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03
{
    internal class Program
    {
        static void Main(string[] args)
        {
int n1, n2, n3; // cria as variaveis
            Console.WriteLine("Escreva o primeiro numero");// cria o texto
n1 = int.Parse(Console.ReadLine()); // armazena o valor do n1
            Console.WriteLine("Escreva o segundo numero");// cria o texto
n2 = int.Parse(Console.ReadLine());// armazena o valor do n2
            n3 = n1 - n2; // soma dos numeros
            Console.WriteLine("Esse e seu numero "+ n3);// insere o texto com valor do total
        }
    }
}
