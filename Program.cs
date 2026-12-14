//program name is relation operator 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace relation_op
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10;
            int b = 25;

            Console.WriteLine(a==b);
            Console.WriteLine(a<=b);
            Console.WriteLine(a>=b);
            Console.WriteLine(a<b);
            Console.WriteLine(a>b);
            Console.WriteLine(a!=b);

            Console.ReadKey();
        }
    }
}
/*
 output

 False
True
False
True
False
True*/ 
