using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2;
            Console.Write("Digite um número");
            n1 = int.Parse(Console.ReadLine());
            Console.Write("Digite outro número");
            n2= int.Parse(Console.ReadLine());
            if (n1 > n2) { Console.WriteLine("O maior número é: " + n1); }
            else { Console.WriteLine("O maior número é: " + n2); }

        }
    }
}
