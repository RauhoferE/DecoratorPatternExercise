namespace DecoratorPattern;

public class BaseController : IMiddleware
{
    public void Execute(string moqRequest, string moqResponse)
    {
        Console.WriteLine("Hit Controller");
    }
}