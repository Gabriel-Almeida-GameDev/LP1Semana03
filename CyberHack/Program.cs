using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace CyberHack
{
    public class Program
    {
        private static void Main(string[] args)
        {
           
            string prompt1 = Console.ReadLine();
            string prompt2 = Console.ReadLine();

            //SystemType Target;

            //Target = prompt1

            string [] commando = args;

            int BF = 0;
            int Ph = 0;
            int Bd = 0;
            int ZD = 0;
            int AIO = 0;
            int QE;


            foreach (string palavra in commando)
                if (palavra == Convert.ToString(HackTool.BruteForce))
                BF = 1;
                else if (palavra == Convert.ToString(HackTool.Phishing))
                Ph = 1;
                else if (palavra == Convert.ToString(HackTool.Backdoor))
                Bd = 1;
                else if (palavra == Convert.ToString(HackTool.ZeroDay))
                ZD = 1;
                else if (palavra == Convert.ToString(HackTool.AIOveride))
                AIO = 1;
                else if (palavra == Convert.ToString(HackTool.QuantumExploit))
                QE = 1;

            string SH = "System Hacked";

            if (prompt1 == Convert.ToString(SystemType.CorporateServer))
            {
                if (Ph == 1)
                {
                    Console.WriteLine();
                }
            }

            
            if (prompt1 == Convert.ToString(SystemType.BankDatabase))
            {
                
            }

            
            if (prompt1 == Convert.ToString(SystemType.SmartCityCore))
            {
                
            }

            
            if (prompt1 == Convert.ToString(SystemType.MilitaryAI))
            {
                
            }
            
        }
    }
}
