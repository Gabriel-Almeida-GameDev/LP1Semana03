using System;
using System.Runtime.Intrinsics;

namespace Testes
{
    public class Program
    {
        private static void Main(string[] args)
        {
            char [] caracteres;
            char V1 = 'a';
            char V2 = 'b';
            char V3 = 'c';
            caracteres = new [] {V1, V2, V3};
            Console.WriteLine($"{caracteres.Length} !");
        }
    }
}
