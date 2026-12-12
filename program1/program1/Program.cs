using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace program1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String name = "abc";
            int age = 20;
            int a = 10;
            int b = 12;
            int total = a + b; 

            Console.WriteLine("your name is "+name);
            Console.WriteLine("your age is "+age);
            Console.WriteLine("total="+total);

        }
    }
}
/*
 * output

 your name is abc
your age is 20
total=22
 */