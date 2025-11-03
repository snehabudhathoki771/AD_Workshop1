// Task 5: To create DateTime of birthdate and current date and time and to calculate age and to add 1p days to the resepective birthdate.
public class Program
{
    public static void Main()
    {
        DateTime birthDate = new DateTime(2005, 07, 12);
        DateTime today = DateTime.Now;

        int age = (int)((today - birthDate).TotalDays / 365);

        Console.WriteLine("Birthdate and time: " + birthDate );
        Console.WriteLine("Current date and time: " + today);
        Console.WriteLine("Age : " + age + " years");

        DateTime birthPlus10 = birthDate.AddDays(10);
        Console.WriteLine("Birthdate + 10 days: " + birthPlus10.ToShortDateString());
    }
}
