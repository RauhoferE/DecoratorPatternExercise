namespace DecoratorPattern;

public class MiddlewareDecorator : IMiddleware
{
    private readonly IMiddleware _middleware;

    public MiddlewareDecorator(IMiddleware middleware)
    {
        _middleware = middleware;
    }

    public virtual void Execute(string moqRequest, string moqResponse)
    {
        this._middleware.Execute(moqRequest, moqResponse);
    }
}