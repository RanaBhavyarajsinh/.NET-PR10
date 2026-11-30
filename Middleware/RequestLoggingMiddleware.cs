
namespace StudentManagementAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Request Started");
            Console.WriteLine("HTTP Method: " + context.Request.Method);
            Console.WriteLine("Request Path: " + context.Request.Path);

            await _next(context);

            Console.WriteLine(
                "Response Status Code: " +
                context.Response.StatusCode
            );

            Console.WriteLine("Request Completed");
        }
    }
}
