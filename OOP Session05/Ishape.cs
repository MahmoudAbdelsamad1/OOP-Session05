using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session05
{
    // Define an interface named IShape with a property Area and a method DisplayShapeInfo.
    // Create two interfaces, ICircle and IRectangle, that inherit from IShape.
    // Implement these interfaces in classes Circle and Rectangle.
    // Test your implementation by creating instances of both classes and displaying their shape information.


    public interface IShape
    {
        double Area { get; }
        void DisplayShapeInfo();
    }

    public interface ICircle : IShape
    {
        double Radius { get; }
    }

    public interface IRectangle : IShape
    {
        double Width { get; }
        double Height { get; }
    }

    public class Circle : ICircle
    {
        public double Radius { get; private set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Area => Math.PI * Radius * Radius;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Circle\nRadius: {Radius}\nArea: {Area:F2}\n");
        }
    }

    public class Rectangle : IRectangle
    {
        public double Width { get; private set; }
        public double Height { get; private set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double Area => Width * Height;

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Rectangle\nWidth: {Width}\nHeight: {Height}\nArea: {Area:F2}\n");
        }


   

    }
}
