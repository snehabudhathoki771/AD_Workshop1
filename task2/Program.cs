// // Task: To demonstrate constant behavior in C# and calculate area & perimeter of a circle.
public class Circle
{
    public const double Pi = 3.14;
    public static double CalculateArea (double radius)
    {
        return Pi * radius * radius;
    }
    public static double CalculatePerimeter(double radius)
    {
        return 2 * Pi * radius;
    }
}

public class Program
{
    public static void Main()
    {
        double radius = 3;
        Console.WriteLine($"The area of circle is {Circle.CalculateArea(radius)}.");
        Console.WriteLine($"The perimeter of circle is {Circle.CalculatePerimeter(radius)}.");
    }
}
