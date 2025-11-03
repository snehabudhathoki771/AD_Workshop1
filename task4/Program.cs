//Task 4: To perform Array operations
public class Program
{
    public static void Main()
    {
        int[] numbers = { 7, 3, 9, 1, 5 };

        Array.Sort(numbers);
        Array.Reverse(numbers);

        Console.WriteLine("Numbers in array:");
        for (int i = 0; i < numbers.Length; i++)
            Console.WriteLine(numbers[i]);

        int index = Array.IndexOf(numbers, 5);
        Console.WriteLine("Index of 5: " + index);
    }
}
