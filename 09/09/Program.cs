using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3, soma, media;
            Console.WriteLine("Nota 1º Bimestre: ");
            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nota 2º Bimestre: ");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Nota 3º Bimestre: ");
            n3 = int.Parse(Console.ReadLine());
            soma = n1 + n2 + n3;
            media = soma / 3;
            Console.WriteLine("A média do aluno é : " + media);


        }
    }
}
