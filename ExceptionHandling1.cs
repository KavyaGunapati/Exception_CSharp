class InvalidGradeException : Exception
{
    public InvalidGradeException(string message) : base(message)
    {
        
    }
}
class GradeValidator
{
    public void Validate(char grade)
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
            if (string.IsNullOrEmpty(grade) || grade.Length != 1)
            {
                throw new InvalidGradeException("Input must be single character");
            }
            char gra = grade[0];
            validator.Validate(gra);
        }catch(InvalidGradeException ex)
        {
            throw new InvalidGradeException("Error:" + ex.Message);
        }
        finally
        {
            Console.WriteLine("This block always executes");
        }
    }
}