//operator
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace relation_op
{
    internal class @operator
    {
        static void main(string[] args) 
        {
            int a = 1;
            int b = 50;
            int c = 60;
            int d = 70;
            int e = 50;
            int f = 80;

            a++;
            b--;
            c += 1;
            d -= 23;
            e *= 5;
            f /= 10;

            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);
            Console.WriteLine(e);
            Console.WriteLine(f);

            Console.ReadKey();
        }
    }
}
/*
 * output
 
 False
True
False
True
False
True
*/