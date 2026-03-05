using System;

namespace RightSize
{
    public class Program
    {
        private static void Main(string[] args)
        {
                foreach (string palavra in args)

                if (palavra.Length > 8)
                {
                    Console.WriteLine("[EARLY STOP]");
                    Console.WriteLine(palavra.Length);
                    break;
                }
                else if (palavra.Length > 3)
                {
                    Console.WriteLine(palavra);
                    Console.WriteLine(palavra.Length);
                }
                
        }
    }
}
