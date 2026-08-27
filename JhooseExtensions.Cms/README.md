# Jhoose Extensions
A collection of Jhoose extensions.

## Jhoose CSP table css override
Overrides the css for the csp table making it way more readable.

### Adding it to your project
1. Add `JhooseExtensions.Cms.1.0.7.nupkg` to `/local-packages`. See section [Setting up local packages](#local-packages) for setting up local packages.
2. Add the snippet below to your `.csproj` to reference the package:
    ```xml
    <ItemGroup>
      <PackageReference Include="JhooseExtensions.Cms" Version="1.0.7" />
    </ItemGroup>
    ```
3. Update `Startup.cs` adding `app.UseJhooseCssOverride()` after `app.UseStaticFiles()`

    ```csharp
    using JhooseExtensions.Cms.Extensions.CssOverrides; // <- add this line
    [...]
    app.UseStaticFiles() // <- make sure this comes first
    app.UseJhooseCssOverride(); // <- add this line
    ``` 

<h2 id="local-packages">Setting up local packages</h3>

Add the snippet below to your `nuget.config` to register local packages:
```xml
<add key="local" value="[your path]/local-packages" />
```
The directory should be placed in the same directory as your `.csproj` file.

```
[project].csproj
/local-packages
  └── JhooseExtensions.Cms.1.0.7.nupkg
```

## Building the project as a nuget package
1. remove `obj` and `bin` folders (rm -rf bin obj)
1. Run `dotnet restore` and `dotnet build`
1. Bump version in `JhooseExtensions.csproj` if needed
1. Run `dotnet pack -c Release -o ./nupkg`

Your nuget package is now available at `nupkg` directory