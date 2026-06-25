using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace iwanttoenhancemypackingcsharpskill
{
    public class List
    {
        
        public List<string> names = ["Nathan", "Genard", "Ian"];
        
        public List()
        {
            Console.WriteLine();
            names.Add("Faith");
            names.Add("Julyan");
            names.Remove("Ian");
            names.Sort();
            foreach (var name in names)
            {
                Console.WriteLine($"Hello {name.ToUpper()}!");
                Console.WriteLine($"My name is {names[0]}.");
                Console.WriteLine($"I've added {names[2]} and {names[3]} to the list.");
                Console.WriteLine($"The list has {names.Count} people in it");

            var index = names.IndexOf("Felipe");
            if (index == -1)
                {
                    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
                }
                else
                {
                    Console.WriteLine($"The name {names[index]} is at index {index}");
                }
                
                index = names.IndexOf("NotFound");
                if (index == -1)
                {
                    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
                }
                else
                {
                    Console.WriteLine($"The Name {names[index]} is the index {index}");
                }
                
                
                Console.WriteLine($"Hello {name.ToUpper()}!");

                
                List<int> fibonacciNumbers = [1, 1];

                while(fibonacciNumbers.Count < 20)
                {
                    var previous = fibonacciNumbers[fibonacciNumbers.Count - 1];
                    var previous2 = fibonacciNumbers[fibonacciNumbers.Count -2];

                    fibonacciNumbers.Add(previous + previous2);

                    foreach (var item in fibonacciNumbers)
                    {
                        Console.WriteLine(item);
                    }
                }


            }
        }

        public static void Main(string[] args)
        {
            new List();
        }



    }
}