using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num;
            Console.WriteLine("Digite seu número");
            num = int.Parse(Console.ReadLine());
            if (num > 0) { Console.WriteLine("Seu número é positivo"); }
            else if (num < 0) { Console.WriteLine("Seu número é negativo"); }
            else { Console.WriteLine("Seu número é zero"); }


        }
    }
}
