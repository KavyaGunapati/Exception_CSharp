class InvalidGradeException : Exception
{
    public InvalidGradeException(string message) : base(massege)
    {
        
    }
}
class GradeValidator
{
    public void Validate(string grade)
    {
        if (grade != 'A' || grade != 'B' || grade != 'C')
        {
            throw new InvalidGradeException("Invalid Grade");
        }
        Console.WriteLine("Valid Grade");
    }
}
class Program
{
    static void Main(string[] args)
    {
        GradeValidator validator = new GradeValidator();
        try
        {
            Console.WriteLine("enter a grade");
            string grade = Console.ReadLine().ToUpper();
            validator.Validate(grade);
        }catch(GradeValidator ex)
        {
            throw new Exception("Error:" + ex.message);
        }
        finally
        {
            Console.WriteLine("This block always executes");
        }
    }
}