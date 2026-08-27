using System.Text;
using Microsoft.AspNetCore.Http;

namespace JhooseExtensions.Cms.Extensions.CssOverrides;

public class JhooseCssInjectionMiddleware
{
    private readonly RequestDelegate _next;
    private const string CssTag =
        $"<link rel=\"stylesheet\" href=\"{ApplicationBuilderExtensions.RequestPath}/jhoose-css-overrides.css\" />";

    public JhooseCssInjectionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/episerver"))
        {
            await _next(context);
            return;
        }

        var originalBody = context.Response.Body;

        using var newBody = new MemoryStream();
        context.Response.Body = newBody;

        try
        {
            await _next(context);

            context.Response.Body = originalBody;

            newBody.Seek(0, SeekOrigin.Begin);

            var isHtml = context.Response.ContentType?.Contains("text/html") == true;

            if (!isHtml)
            {
                await newBody.CopyToAsync(originalBody);
                return;
            }

            var reader = new StreamReader(newBody);
            var html = await reader.ReadToEndAsync();

            if (html.Contains("</head>", StringComparison.OrdinalIgnoreCase))
            {
                html = html.Replace(
                    "</head>",
                    $"{CssTag}</head>",
                    StringComparison.OrdinalIgnoreCase
                );
            }

            var bytes = Encoding.UTF8.GetBytes(html);
            context.Response.ContentLength = bytes.Length;
            await originalBody.WriteAsync(bytes);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }
}
