using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EX09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3, media;
            Console.WriteLine("Escolha um número:");
            n1= int.Parse(Console.ReadLine());  
            Console.WriteLine("Escolha outro número:");
            n2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Escolha mais um número:");
            n3 = int.Parse(Console.ReadLine());
            media = (n1 + n2 + n3) / 3;
            Console.WriteLine("A média dos aluno é: " + media);



        }
    }
}
