using System;
using System.Reflection.Metadata;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        Console.WriteLine("Hello World! This is the Shapes Project.");

        Square square1 = new Square("Rojo", 1.2);
        Console.WriteLine($"{square1.GetColor()}, aREA: {square1.GetArea()}");

        Rectangle rectangle1 = new Rectangle("Azul", 2.2, 5);
        Console.WriteLine($"{rectangle1.GetColor()}, aREA: {rectangle1.GetArea()}");

        Circle circle1 = new Circle("Verde", 22.5);
        Console.WriteLine($"{circle1.GetColor()}, aREA: {circle1.GetArea()}");

        List<Shape> shapes1 = new();

        shapes1.Add(square1);
        shapes1.Add(rectangle1);
        shapes1.Add(circle1);
        Console.WriteLine("Using List");

        foreach (Shape shape in shapes1)
        {
            Console.WriteLine($"- {shape.GetColor()}, aREA: {shape.GetArea()}");
        }
    }
}