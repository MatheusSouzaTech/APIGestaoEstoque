using Microsoft.AspNetCore.Mvc;
public abstract class BaseController : ControllerBase
{
    protected readonly HandlerFactory HandlerFactory;

    protected BaseController(HandlerFactory handlerFactory)
    {
        HandlerFactory = handlerFactory;
    }
}
