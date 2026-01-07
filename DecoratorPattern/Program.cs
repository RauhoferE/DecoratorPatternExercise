namespace DecoratorPattern;

class Program
{
    static void Main(string[] args)
    {
        var controller = new BaseController();
        controller.Execute("request", "response");
        var logginWrapper = new LoggingMiddleware(controller);
        logginWrapper.Execute("request", "response");
        var authWrapper =  new AuthMiddleware(logginWrapper);
        //authWrapper.Execute("request", "response");
        authWrapper.Execute("Authorization", "response");
    }
}