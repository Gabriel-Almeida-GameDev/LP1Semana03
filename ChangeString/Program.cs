using System;
using System.Net.WebSockets;
using Microsoft.VisualBasic.FileIO;

namespace ChangeString
{
    public class Program
    {
        private static void Main(string[] args)
        {
            string [] texto = args;
            char caracter = char.Parse(args[args.Length-1]);
            
            string setup = "";
            string print = "";

            int clock = texto.Length - 1;

            foreach (string palavra in texto)
            {
                if (clock == 0)
                    break;
                else
                setup += palavra + " ";
                clock -= 1;
            }
            
            foreach (char letra in setup)
            {
            if (letra == caracter)
                print += "x";
            else
                print += letra;
            }

            Console.Write(print);

            }
        }
    }

