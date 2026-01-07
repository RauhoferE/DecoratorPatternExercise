namespace DecoratorPattern;

public class AuthMiddleware : MiddlewareDecorator
{
    public AuthMiddleware(IMiddleware middleware) : base(middleware)
    {
    }

    public override void Execute(string moqRequest, string moqResponse)
    {
        if (!moqRequest.Contains("Authorization"))
        {
            Console.WriteLine("No Authorization Header found");
            return;
        }
        
        Console.WriteLine("Authorization Header found");
        base.Execute(moqRequest, moqResponse);
    }
}