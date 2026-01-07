namespace DecoratorPattern;

public interface IMiddleware
{
    public void Execute(string moqRequest, string moqResponse);
}