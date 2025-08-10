using AirportSecurityMiddlewareDemo.Extensions;
using AirportSecurityMiddlewareDemo.Middlewares;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Gelişmiş VIP Route Handler
app.MapGet("/vip", async context =>
{
    var code = context.Request.Query["code"].ToString();
    context.Response.ContentType = "text/plain; charset=utf-8";
    if (string.IsNullOrEmpty(code))
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("VIP kodu gerekli! Örn: /vip?code=CODE");
        return;
    }

    if (code != "SECRET123")
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Geçersiz VIP kodu! Erişim engellendi.");
        return;
    }

    await context.Response.WriteAsync("VIP Girişi: Hoş geldiniz, hızlı geçiş sağlandı!");
});

// Regular Route (Middleware zinciri ile)
app.Map("/regular", regularApp =>
{
    regularApp.UseSecurityCheck();
    regularApp.UsePassportControl();
    regularApp.UseCustomsCheck();
    regularApp.UseBoarding();
});

// Diğer tüm rotalar
app.MapFallback(async context =>
{
    context.Response.ContentType = "text/plain; charset=utf-8";
    await context.Response.WriteAsync("Geçersiz giriş noktası! Lütfen /vip veya /regular kullanın.");
});

app.Run();
