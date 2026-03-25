using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idadeatual, idadefutura;
            Console.WriteLine("Digite a idade atual: ");
            idadeatual = int.Parse(Console.ReadLine());
            idadefutura = idadeatual + 10;
            Console.WriteLine("Sua idade daqui 10 anos será " + idadefutura);


        }
    }
}
