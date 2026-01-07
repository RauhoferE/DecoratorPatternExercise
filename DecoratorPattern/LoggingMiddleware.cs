namespace DecoratorPattern;

public class LoggingMiddleware : MiddlewareDecorator
{
    public LoggingMiddleware(IMiddleware middleware) : base(middleware)
    {
    }

    public override void Execute(string moqRequest, string moqResponse)
    {
        Console.WriteLine($"Logging Before Request:{moqRequest} Response:{moqResponse}");
        base.Execute(moqRequest, moqResponse);
        Console.WriteLine($"Logging After Request:{moqRequest} Response:{moqResponse}");
    }
}