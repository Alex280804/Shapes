using ShapeModels;

namespace Shapes;
public class Program
{

    public static void Main()
    {
        List<I2DObject> shapes = new List<I2DObject>();
        Circle circle = new Circle(2);
        Rectangle rectangle = new Rectangle(3,4);
        shapes.Add(circle);
        shapes.Add(rectangle);

        foreach(I2DObject shape in shapes)
        {
            Console.WriteLine($"Area: {shape.Circumference}");
            Console.WriteLine($"Circumference: {shape.Area}");

        }


    }

}

