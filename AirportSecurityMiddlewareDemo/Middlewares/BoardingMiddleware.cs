namespace AirportSecurityMiddlewareDemo.Middlewares
{
    public class BoardingMiddleware
    {
        private readonly RequestDelegate _next;

        public BoardingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine("[Biniş Kapısı] Uçağa yönlendiriliyorsunuz...");
            await context.Response.WriteAsync("Tebrikler! Uçağa binebilirsiniz.");
        }
    }
}
