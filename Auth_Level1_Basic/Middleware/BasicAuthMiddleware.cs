using System.Net.Http.Headers;
using System.Text;
using Auth_Level1_Basic.Data;
using Auth_Level1_Basic.Models;
using Microsoft.EntityFrameworkCore;

namespace Auth_Level1_Basic.Middleware;

public class BasicAuthMiddleware
{
    private readonly RequestDelegate _next;

    public BasicAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context, AppDbContext db)
    {
        var path = context.Request.Path;

        // Allow Swagger without authentication
        if (path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

        if (string.IsNullOrEmpty(authHeader))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Authorization header missing");
            return;
        }

        try
        {
            var header = AuthenticationHeaderValue.Parse(authHeader);

            if (!header.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Authorization scheme not supported");
                return;
            }

            var credentialBytes = Convert.FromBase64String(header.Parameter);
            var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

            var username = credentials[0];
            var password = credentials[1];

            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);

            if (user == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid username or password");
                return;
            }

            context.Items["User"] = user;
        }
        catch
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid Authorization format");
            return;
        }

        await _next(context);
    }
}
