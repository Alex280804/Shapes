using ShapeModels;

namespace Shapes;
public class Program
{

    public static void Main()
    {
        Circle circle = new Circle(20);
        Rectangle rectangle = new Rectangle(30,40);
        Square square = new Square(30);
        Triangle triangle = new Triangle(15,20,30);

        Console.WriteLine("Rectangle");
        Console.WriteLine($"Area: {rectangle.Area}");
        Console.WriteLine($"Circumference: {rectangle.Circumference}");

        Console.WriteLine("Circle");
        Console.WriteLine($"Area: {circle.Area}");
        Console.WriteLine($"Circumference: {circle.Circumference}");

        Console.WriteLine("Square");
        Console.WriteLine($"Area: {square.Area}");
        Console.WriteLine($"Circumference: {square.Circumference}");

        Console.WriteLine("Triangle");
        Console.WriteLine($"Area: {triangle.Area}");
        Console.WriteLine($"Circumference: {triangle.Circumference}");
    }

}

