using System.Runtime.Intrinsics.X86;

public abstract class Shape
{

    public abstract double GetArea();
}
public class Circle : Shape
{
    private double radius;
    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
       return Math.PI * Math.Pow(radius, 2);
    }
    
}

public class Rektangel : Shape
{

    private double height;
    private double width;
    public Rektangel(double height, double width)
    {
        this.height = height;
        this.width = width;
    }

    public override double GetArea()
    {
        return height * width;
    }
}
public class Trekant : Shape
{

    double Trekant_height, Trekant_width;

    public Trekant(double Trekant_height, double Trekant_width)
    {
        this.Trekant_height = Trekant_height;
        this.Trekant_width = Trekant_width;
    }

    public override double GetArea()
    {
        return (Trekant_height * Trekant_width) / 2.0;
    }
}

class Program
{
    static void Main()
    {

            List<Shape> Shapes_area = new();
            Shapes_area.Add(new Circle(10));
            Shapes_area.Add(new Rektangel(10,20));
            Shapes_area.Add(new Trekant(10,20));
            foreach(Shape i in Shapes_area)
        {
            Console.WriteLine(i + " areal: " + i.GetArea());
        }
    }
}