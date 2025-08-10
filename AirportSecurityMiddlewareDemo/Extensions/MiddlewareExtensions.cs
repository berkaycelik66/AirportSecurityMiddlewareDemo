using AirportSecurityMiddlewareDemo.Middlewares;

namespace AirportSecurityMiddlewareDemo.Extensions
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityCheck(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityCheckMiddleware>();
        }
        public static IApplicationBuilder UsePassportControl(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<PassportControlMiddleware>();
        }
        public static IApplicationBuilder UseCustomsCheck(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<CustomsCheckMiddleware>();
        }
        public static IApplicationBuilder UseBoarding(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<BoardingMiddleware>();
        }
    }
}
