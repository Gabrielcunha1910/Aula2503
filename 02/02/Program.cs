using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //leia 2 numero e mostre a soma deles
            int n1, n2, n3;//cria a varialvel
            Console.WriteLine("escreva o primeiro numero: ");//insere texto
            n1 = int.Parse(Console.ReadLine());// armazenando valor no n1
            Console.WriteLine("escreva o segundo numero: ");//insere texto
            n2 = int.Parse(Console.ReadLine());// armazenando valor no n2
            n3 = n1 + n2; // soma 
            Console.WriteLine("esse e o resultado da soma:" + n3);// insere o texto com valor do n3

        }
    }
}
