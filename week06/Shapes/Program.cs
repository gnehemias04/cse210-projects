using System;

class Program
{
    static void Main(string[] args)
    {
        Square square = new Square("Red", 4);

        Rectangle rectangle = new Rectangle("Pink", 8, 4);

        Circle circle = new Circle("Brown", 4.5);


        List<Shape> shapes = new List<Shape>();
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);



        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"The color is {shape.GetColor()} and the area {shape.GetArea()}");
        }

    }


}