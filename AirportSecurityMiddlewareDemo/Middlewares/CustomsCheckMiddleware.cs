namespace AirportSecurityMiddlewareDemo.Middlewares
{
    public class CustomsCheckMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomsCheckMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine("[Gümrük Kontrolü] Beyan edilen eşyalar kontrol ediliyor...");

            context.Response.ContentType = "text/plain; charset=utf-8";

            if (context.Request.Query.ContainsKey("restrictedItem"))
            {
                await context.Response.WriteAsync("Yasaklı ürün beyan edildi! Uçağa binemezsiniz.");
                return;
            }

            await _next(context);
        }
    }
}
