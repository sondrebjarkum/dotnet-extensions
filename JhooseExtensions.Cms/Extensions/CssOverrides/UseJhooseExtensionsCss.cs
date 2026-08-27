using EPiServer.Framework.Web.Resources;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.FileProviders;

namespace JhooseExtensions.Cms.Extensions.CssOverrides;

public static class ApplicationBuilderExtensions
{
    public const string RequestPath = "/modules/jhooseextensions/clientresources";

    public static IApplicationBuilder UseJhooseCssOverride(this IApplicationBuilder app)
    {
        var fileProvider = new ManifestEmbeddedFileProvider(
            typeof(ApplicationBuilderExtensions).Assembly,
            "ClientResources"
        );
        app.UseStaticFiles(
            new StaticFileOptions { FileProvider = fileProvider, RequestPath = RequestPath }
        );
        Console.WriteLine("✅ Registered static Jhoose css override!");
        Console.WriteLine($"   - path: {RequestPath}/jhoose-css-overrides.css");

        app.UseMiddleware<JhooseCssInjectionMiddleware>();

        Console.WriteLine("✅ Registered static Jhoose css override middleware!");
        return app;
    }
}
