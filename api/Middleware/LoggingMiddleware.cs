using Microsoft.AspNetCore.Http;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Api.Middleware {
    public class LoggingMiddleware {
        private readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context) {
            var sw = Stopwatch.StartNew();
            await _next(context);
            sw.Stop();
            Console.WriteLine($"[Request] {context.Request.Method} {context.Request.Path} took {sw.ElapsedMilliseconds}ms");
        }
    }
}
