using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sal, aumento;
            Console.WriteLine("Digite seu salário");
            sal = int.Parse(Console.ReadLine());
            aumento = (sal * 10);
            if (sal<2000) { Console.WriteLine("Seu salário é " + aumento); }
            else { Console.WriteLine("Seu salário é: " + sal); }
            {

            }

        }
    }
}
