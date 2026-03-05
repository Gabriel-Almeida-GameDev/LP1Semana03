using System;
using System.Runtime.Intrinsics.X86;
using System.Xml;

namespace ArrayMul
{
    public class Program
    {
        private static void Main(string[] args)
        {
            string [] translator = args;

            float n0 = float.Parse(translator[0]);
            float n1 = float.Parse(translator[1]);
            float n2 = float.Parse(translator[2]);
            float n3 = float.Parse(translator[3]);
            float n4 = float.Parse(translator[4]);
            float n5 = float.Parse(translator[5]);

            float [] Ma1 = {n0, n1};
            float [] Ma2 = {n2, n3};
            float [][] Ma = {Ma1, Ma2};

            float [] Mb = {n2, n3};

            
            for (float linha = 0; linha = Ma.Length; linha++)
            {
                for (float valor in linha)
                {
                    n0 * n4 + n1 * n5
                    n2 * n4 + n3 * n5
                }
            }




            //string s1 = $"x={x:f1}";

            //string s2 = $".{10,4:x}. e .{11,−4:x}.";
            //→ ". a. e .b ."
        }
    }
}
