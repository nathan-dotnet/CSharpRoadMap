using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace iwanttoenhancemypackingcsharpskill
{
    public class Numbers
    {
        public Numbers()
        {
            // float a = 19;
            // float b = 23;
            // float c = a + b;
            // Console.WriteLine(c);

            // c = a - b;
            // Console.WriteLine(c);

            // c = a * b;
            // Console.WriteLine(c);   

            // c = a / b;
            // Console.WriteLine(c);
        }
        public void OrderPrecedence()
        {
            // int a = 7;
            // int b = 4;
            // int c = 3;
            // int d = (a + b) / c;
            // int e = (a + b) % c;
            // Console.WriteLine($"quotient: {d}");
            // Console.WriteLine($"remainder: {e}");


            // int max = int.MaxValue;
            // int min = int.MinValue;
            // Console.WriteLine($"The range of integers is {min} to {max}");

            // int what = max + 3;
            // Console.WriteLine($"An example of overflow: {what}");    



            double radius = 2.50;
            double area = Math.PI * radius * radius;  // Note: Use Math.PI instead of math.pi
            Console.WriteLine(area);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            //Instantiate the numbers class to run the code in the constructor
            Numbers numbersInstance = new Numbers();

            numbersInstance.OrderPrecedence();
        }
    }
}