# RaTeX — .NET

Native LaTeX math rendering for .NET — no JavaScript, no WebView.
Multi-targets `netstandard2.0` (Unity, Xamarin, .NET Framework 4.6.1+) and `net10.0` (AOT-compatible).
Returns a platform-agnostic `DisplayList`; you draw it on any canvas.

## Out of the box

1. **Add package** — in your project:
   ```bash
   dotnet add package RaTeX
   ```
2. **Parse and render:**
   ```csharp
   using RaTeX;

   var displayList = RaTeXEngine.ParseAndLayout(@"\frac{-b \pm \sqrt{b^2-4ac}}{2a}");

   foreach (var item in displayList.Items)
   {
       if (item is GlyphPathItem glyph)
           DrawGlyph(glyph.Font, glyph.CharCode, glyph.X * fontSize, glyph.Y * fontSize);
       else if (item is LineItem line)
           DrawLine(line.X1 * fontSize, line.Y1 * fontSize, line.X2 * fontSize, line.Y2 * fontSize, line.Thickness * fontSize);
       else if (item is RectItem rect)
           FillRect(rect.X * fontSize, rect.Y * fontSize, rect.Width * fontSize, rect.Height * fontSize);
   }
   ```
   All geometry is in **em units** — multiply by your target font size in pixels to get screen coordinates.

## Local development (building from source)

**Prerequisites:**
- Rust 1.70+ (`rustup.rs`)
- `cross` for cross-compilation: `cargo install cross --git https://github.com/cross-rs/cross`
- .NET 10 SDK

Build from repo root:
```bash
bash platforms/dotnet/build-dotnet.sh
# → platforms/dotnet/runtimes/{rid}/native/ratex_ffi.{dll,so,dylib}
# → platforms/dotnet/artifacts/RaTeX.{version}.nupkg
```

Include as a local project reference:
```xml
<!-- your .csproj -->
<ItemGroup>
  <ProjectReference Include="path/to/RaTeX/platforms/dotnet/src/RaTeX/RaTeX.csproj" />
</ItemGroup>
```

Run tests:
```bash
dotnet test platforms/dotnet/src/RaTeX.Tests
```

## Usage

### Basic: parse and iterate

```csharp
using RaTeX;

var displayList = RaTeXEngine.ParseAndLayout(@"\int_0^\infty e^{-x^2}\,dx = \frac{\sqrt{\pi}}{2}");

Console.WriteLine($"Width: {displayList.Width} em, Height: {displayList.Height} em");

foreach (var item in displayList.Items)
{
    switch (item)
    {
        case GlyphPathItem glyph:
            // glyph.Font     — font face name (e.g. "KaTeX_Main-Regular")
            // glyph.CharCode — Unicode code point
            // glyph.X, glyph.Y — position in em units
            // glyph.Color    — RGBA color
            break;

        case LineItem line:
            // line.X1, line.Y1, line.X2, line.Y2 — endpoints in em units
            // line.Thickness — stroke width in em units
            break;

        case RectItem rect:
            // rect.X, rect.Y, rect.Width, rect.Height — in em units
            break;

        case PathItem path:
            // path.Commands — MoveToCommand, LineToCommand, CubicToCommand, QuadToCommand, CloseCommand
            break;
    }
}
```

### Options: display mode and color

```csharp
// Inline / text style (default is display/block)
var inline = RaTeXEngine.ParseAndLayout(@"e^{i\pi}+1=0", new RaTeXOptions
{
    DisplayMode = false,
});

// Custom foreground color (blue)
var colored = RaTeXEngine.ParseAndLayout(@"\vec{F} = m\vec{a}", new RaTeXOptions
{
    DisplayMode = true,
    Color = new RaTeXColor(r: 0.118f, g: 0.533f, b: 0.898f),  // #1E88E5
});
```

Explicit LaTeX colors (`\color{...}`, `\textcolor{...}`) always take precedence over the default color option.

### Chemistry and physics units

```csharp
// mhchem \ce
var chem = RaTeXEngine.ParseAndLayout(@"\ce{H2SO4 + 2NaOH -> Na2SO4 + 2H2O}");

// \pu for value + unit
var unit = RaTeXEngine.ParseAndLayout(@"\pu{1.5e-3 mol//L}");
```

### Error handling

```csharp
try
{
    var dl = RaTeXEngine.ParseAndLayout(@"\frac{1}{");   // incomplete expression
}
catch (RaTeXException ex)
{
    Console.Error.WriteLine($"LaTeX parse error: {ex.Message}");
}
```

### ASP.NET Core / server-side (PNG / SVG)

`ParseAndLayout` is thread-safe — safe to call from multiple request threads concurrently. The returned `DisplayList` is fully managed; no native lifetime concerns after the call returns.

```csharp
// Minimal API endpoint that renders LaTeX to JSON display list
app.MapGet("/render", (string latex) =>
{
    try
    {
        var dl = RaTeXEngine.ParseAndLayout(latex);
        return Results.Ok(dl);
    }
    catch (RaTeXException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});
```

### AOT (NativeAOT / trimming)

The package is fully AOT-compatible on `net7.0`+:
- P/Invoke uses `[LibraryImport]` — marshaling code is source-generated at build time.
- JSON deserialization uses `System.Text.Json` source generation — no runtime reflection.
- `<IsAotCompatible>true</IsAotCompatible>` ensures the MSBuild AOT analyzer checks for regressions.

No extra annotations or `rd.xml` entries needed.

## DisplayList types

| Type | Key properties |
|---|---|
| `GlyphPathItem` | `Font`, `CharCode`, `X`, `Y`, `Color` |
| `LineItem` | `X1`, `Y1`, `X2`, `Y2`, `Thickness`, `Color` |
| `RectItem` | `X`, `Y`, `Width`, `Height`, `Color` |
| `PathItem` | `X`, `Y`, `Commands[]`, `Color` |

All coordinates are in **em units**. Scale by font size in pixels for screen output.

`PathItem.Commands` contains `MoveToCommand`, `LineToCommand`, `CubicToCommand` (cubic Bézier), `QuadToCommand` (quadratic Bézier), and `CloseCommand`. Unknown command types are silently ignored for forward compatibility.

## Publishing (maintainers)

- **Local pack:**
  ```bash
  dotnet pack platforms/dotnet/src/RaTeX -c Release -o platforms/dotnet/artifacts/
  ```
- **NuGet.org:** set `NUGET_API_KEY` as a repository secret, then push a version tag.
- **CI:** push tag `v{VERSION}` → `.github/workflows/release-dotnet.yml` cross-compiles `ratex_ffi` for all six RIDs (linux-x64, linux-arm64, win-x64, win-arm64, osx-x64, osx-arm64), packs, and publishes to NuGet.org automatically.

**Troubleshooting:**
- `DllNotFoundException` — run `build-dotnet.sh` first to produce the native library for your platform, or reference the NuGet package which includes prebuilt binaries.
- `RaTeXException: ...` — the LaTeX expression contains a syntax error; inspect `ex.Message` for the location reported by the Rust parser.
