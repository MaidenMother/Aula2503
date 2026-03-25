using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
                Console.WriteLine("Digite um número:");
            num = int.Parse(Console.ReadLine());
            if (num > 100) { Console.WriteLine("Seu número é maior que 100."); }
            else { Console.WriteLine("Seu número é menor que 100."); }
        }
    }
}
