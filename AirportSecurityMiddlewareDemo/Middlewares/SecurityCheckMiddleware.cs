namespace AirportSecurityMiddlewareDemo.Middlewares
{
    public class SecurityCheckMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityCheckMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine("[Güvenlik Kontrolü] Çanta taranıyor...");

            context.Response.ContentType = "text/plain; charset=utf-8";

            if (context.Request.Query.ContainsKey("dangerousItem"))
            {
                await context.Response.WriteAsync("Yasaklı eşya tespit edildi! Uçağa binemezsiniz.");
                return;
            }

            await _next(context);
        }
    }
}
