namespace AirportSecurityMiddlewareDemo.Middlewares
{
    public class PassportControlMiddleware
    {
        private readonly RequestDelegate _next;

        public PassportControlMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine("[Pasaport Kontrolü] Kimlik doğrulanıyor...");

            context.Response.ContentType = "text/plain; charset=utf-8";

            if (!context.Request.Query.ContainsKey("passport"))
            {
                await context.Response.WriteAsync("Pasaport bulunamadı! Uçağa binemezsiniz.");
                return;
            }

            await _next(context);
        }
    }
}
