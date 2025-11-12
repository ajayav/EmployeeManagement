namespace EmployeeManagement;

public class LogMiddleware
{
    public RequestDelegate _next;

    public LogMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        context.Request.EnableBuffering();
        await _next(context);
    }
}