//Task 3: To declare different data types and perform simple type conversions.
public class Program
{
    public static void Main()
    {
        byte b = 1;
        short s = 100;
        int i = 1;
        long l = 1000L;
        float f = 1.5F;
        double d = 1.15;
        decimal dec = 1.11M;
        char c = 'A';
        bool flag = true;

        string intToString = i.ToString();
        double stringToDouble = Convert.ToDouble("3.14");

        Console.WriteLine($"byte: {b}");
        Console.WriteLine($"short: {s}");
        Console.WriteLine($"int: {i}");
        Console.WriteLine($"long: {l}");
        Console.WriteLine($"float: {f}");
        Console.WriteLine($"double: {d}");
        Console.WriteLine($"decimal: {dec}");
        Console.WriteLine($"char: {c}");
        Console.WriteLine($"bool: {flag}");
        Console.WriteLine($"int to string: {intToString}");
        Console.WriteLine($"string to double: {stringToDouble}");
    }
}
