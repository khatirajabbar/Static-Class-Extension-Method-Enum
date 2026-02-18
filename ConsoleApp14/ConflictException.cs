namespace ConsoleApp14;

public class ConflictException : Exception
{
    public ConflictException(string message) : base(message) { }
}