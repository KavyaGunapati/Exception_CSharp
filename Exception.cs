try
{
    Console.WriteLine("Enter a number:");
    int num = int.Parse(Console.ReadLine());
    Console.WriteLine($"You entered {num}");
}
catch (FormatException)
{
    Console.WriteLine("Invalid input!");
}
finally
{
    Console.WriteLine("This is a finally block");
}