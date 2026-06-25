using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace iwanttoenhancemypackingcsharpskill
{
    public class Tuples
    {
        public Tuples()
        {
        var pt = (X: 1, Y:2);

        var slope = (double)pt.Y / (double)pt.X;
        Console.WriteLine($"A line from the origin to the point {pt} has a slope of {slope}.");

        pt.X = pt.X + 5;
            {
                Console.WriteLine($"The point is not at {pt}");
            }

        var pt2 = pt with { Y = 10 };
        Console.WriteLine($"The Point 'pt2' is at {pt2}.");

        var subscript = (A: 0, B: 0);
        subscript = pt;
        Console.WriteLine(subscript);

       // Existing tuples from your snippet
        var namedData = (Name: "Morning observation", Temp: 17, Wind: 4);
        var person = (FirstName: "Nathaniel", LastName: "Lucero");
        var order = (Product: "guitar picks", style: "triangle", quantity: 500, UnitPrice: 0.10m);
        var date = (Time: DateTime.Now, Location: "Philippines");

        // Displaying the new tuples
        Console.WriteLine($"Data: {namedData.Name} and the temperature right now is {namedData.Temp}°C and the wind is {namedData.Wind}");
        Console.WriteLine($"Person: {person.FirstName} {person.LastName}");
        Console.WriteLine($"Order: {order.Product} and the style is {order.style} with a quantity of {order.quantity} and a unit price of {order.UnitPrice}");
        Console.WriteLine($"Date and Time: {date.Time}, Where: {date.Location}");

        
        Point pt3 = new Point(1,1);
        var pt4 = pt3 with { Y = 10};
        Console.WriteLine($"The two points are {pt3} and {pt4}");

        double slopeResult = pt4.Slope();
        Console.WriteLine($"The slope of {pt4} is {slopeResult}");

        }


        public record struct Point(int X, int Y)
        {
            public double Slope() => (double)Y / (double)X;

        }

        public static void Main(string[] args)
        {
            new Tuples();
        }
    }
}