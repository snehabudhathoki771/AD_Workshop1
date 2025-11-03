//Task 5: Creating list and ditionary and perfoming task like add, remove etc..

public class Program
{
    public static void Main()
    {
        List<string> fruits = new List<string> { "Apple", "Mango", "Banana" };
        fruits.Add("Orange"); 
        fruits.Remove("Apple");

        Console.WriteLine("Fruits in list:");
        foreach (var f in fruits)
            Console.WriteLine(f);

        Dictionary<int, string> fruitDict = new Dictionary<int, string>
        {
            {1, "Apple"},
            {2, "Mango"},
            {3, "Banana"}
        };
        fruitDict.Add(4, "Orange");

        Console.WriteLine("\nFruit Dictionary:");
        foreach (var item in fruitDict)
            Console.WriteLine(item.Key + ": " + item.Value);
    }
}
