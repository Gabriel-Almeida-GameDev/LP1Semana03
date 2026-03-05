using System;
using System.Runtime.Serialization;

namespace CyberHack
{
    public class Program
    {
        private static void Main(string[] args)
        {
            enum HackTool
            {
                BruteForce,
                Phishing,
                Backdoor,
                ZeroDay,
                AIOveride,
                QuantumExploit
            }

            enum SystemType
            {
                CorporateServer,
                BankDatabase,
                SmartCityCore,
                MiliraryAI
            }
        }
    }
}
