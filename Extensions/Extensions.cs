namespace Extensions;

public static class MyExtensions
{
    
    public static void PrintUpper(this string text)
    {
        Console.WriteLine(text.ToUpper()+ " from extension method");
    }
    
    public static void addPlus(this int number)
    {
        Console.WriteLine(number + 10);
    }
    
}