// input demo from user
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace input_user
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter name:");
            string name = Console.ReadLine();

            Console.Write("enter city:");
            string city= Console.ReadLine();

            Console.Write("enter age:");
            int age=int.Parse(Console.ReadLine());

            //int age=Convert.ToInt32(Console.ReadLine());

            Console.Write("\nenter number one:");
            int num1=Convert.ToInt32(Console.ReadLine());

            Console.Write("enter number two:");
            int num2=Convert.ToInt32(Console.ReadLine());

            int add = num1 + num2;
            int sub=num1 - num2;
            int mul=num1 * num2;
            int div=num1 / num2;

            Console.WriteLine("\nname is " + name);
            Console.WriteLine("city is " + city);
            Console.WriteLine("age is " + age);
            Console.WriteLine("\naddition is="+add);
            Console.WriteLine("subtraction is="+sub);
            Console.WriteLine("multiplication is="+mul);
            Console.WriteLine("division="+div);
            //Console.writeread();

        }
    }
}
/*
 * output
 
enter name:parth
enter city:rajkot
enter age:21

enter number one:2
enter number two:2

name is parth
city is rajkot
age is 21

addition is=4
subtraction is=0
multiplication is=4
division=1
*/
