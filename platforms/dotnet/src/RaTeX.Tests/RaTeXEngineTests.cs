using System.Text.Json;
using RaTeX.Json;
using Xunit;

namespace RaTeX.Tests;

public class DisplayListDeserializationTests
{
    private static readonly JsonSerializerOptions Options = DisplayListContext.Default.Options;

    [Fact]
    public void Deserializes_GlyphPath_item()
    {
        const string json = """
            {
              "version": 1,
              "width": 1.5,
              "height": 0.9,
              "depth": 0.2,
              "items": [
                {
                  "type": "GlyphPath",
                  "x": 0.1, "y": 0.2, "scale": 1.0,
                  "font": "Math-Italic",
                  "char_code": 120,
                  "color": { "r": 0.0, "g": 0.0, "b": 0.0, "a": 1.0 }
                }
              ]
            }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        Assert.Equal(1, raw.Version);
        Assert.Equal(1.5, raw.Width);
        Assert.Equal(0.9, raw.Height);
        Assert.Equal(0.2, raw.Depth);
        Assert.Single(raw.Items);

        var glyph = Assert.IsType<GlyphPathItem>(raw.Items[0]);
        Assert.Equal(0.1, glyph.X);
        Assert.Equal("Math-Italic", glyph.Font);
        Assert.Equal(120u, glyph.CharCode);
        Assert.Equal(1f, glyph.Color.A);
    }

    [Fact]
    public void Deserializes_Line_item()
    {
        const string json = """
            {
              "version": 1, "width": 2.0, "height": 1.0, "depth": 0.0,
              "items": [
                { "type": "Line", "x": 0.0, "y": 0.5, "width": 2.0, "thickness": 0.04,
                  "color": { "r": 0.0, "g": 0.0, "b": 0.0, "a": 1.0 } }
              ]
            }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        var line = Assert.IsType<LineItem>(raw.Items[0]);
        Assert.Equal(2.0, line.Width);
        Assert.Equal(0.04, line.Thickness);
        Assert.Null(line.Dashed); // optional field absent → null
    }

    [Fact]
    public void Deserializes_Rect_item()
    {
        const string json = """
            {
              "version": 1, "width": 1.0, "height": 1.0, "depth": 0.0,
              "items": [
                { "type": "Rect", "x": 0.1, "y": 0.1, "width": 0.5, "height": 0.3,
                  "color": { "r": 1.0, "g": 0.0, "b": 0.0, "a": 1.0 } }
              ]
            }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        var rect = Assert.IsType<RectItem>(raw.Items[0]);
        Assert.Equal(0.5, rect.Width);
        Assert.Equal(0.3, rect.Height);
        Assert.Equal(1f, rect.Color.R);
    }

    [Fact]
    public void Deserializes_Path_with_commands()
    {
        const string json = """
            {
              "version": 1, "width": 1.0, "height": 1.0, "depth": 0.0,
              "items": [
                {
                  "type": "Path", "x": 0.0, "y": 0.0, "fill": true,
                  "color": { "r": 0.0, "g": 0.0, "b": 0.0, "a": 1.0 },
                  "commands": [
                    { "type": "MoveTo",  "x": 0.0, "y": 0.0 },
                    { "type": "LineTo",  "x": 1.0, "y": 0.0 },
                    { "type": "CubicTo", "x1": 1.2, "y1": 0.1, "x2": 1.3, "y2": 0.5, "x": 1.0, "y": 1.0 },
                    { "type": "QuadTo",  "x1": 0.5, "y1": 1.2, "x": 0.0, "y": 1.0 },
                    { "type": "Close" }
                  ]
                }
              ]
            }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        var path = Assert.IsType<PathItem>(raw.Items[0]);
        Assert.True(path.Fill);
        Assert.Equal(5, path.Commands.Length);
        Assert.IsType<MoveToCommand>(path.Commands[0]);
        Assert.IsType<LineToCommand>(path.Commands[1]);
        Assert.IsType<CubicToCommand>(path.Commands[2]);
        Assert.IsType<QuadToCommand>(path.Commands[3]);
        Assert.IsType<CloseCommand>(path.Commands[4]);

        var cubic = (CubicToCommand)path.Commands[2]!;
        Assert.Equal(1.2, cubic.X1);
        Assert.Equal(1.3, cubic.X2);
    }

    [Fact]
    public void Unknown_item_type_is_null_and_filtered_by_engine()
    {
        // Protocol rule: decoders must ignore unknown item variants.
        const string json = """
            {
              "version": 1, "width": 1.0, "height": 1.0, "depth": 0.0,
              "items": [
                { "type": "FutureItem", "data": 42 },
                { "type": "GlyphPath", "x": 0.0, "y": 0.0, "scale": 1.0,
                  "font": "Main-Regular", "char_code": 65,
                  "color": { "r": 0, "g": 0, "b": 0, "a": 1 } }
              ]
            }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        Assert.Equal(2, raw.Items.Length);
        Assert.Null(raw.Items[0]); // unknown type → null
        Assert.IsType<GlyphPathItem>(raw.Items[1]);
    }

    [Fact]
    public void Missing_optional_fields_use_defaults()
    {
        // version is optional per protocol; missing → 0
        const string json = """
            { "width": 1.0, "height": 0.8, "depth": 0.1, "items": [] }
            """;

        var raw = JsonSerializer.Deserialize<DisplayListJson>(json, Options)!;
        Assert.Equal(0, raw.Version);
        Assert.Empty(raw.Items);
    }
}

/// <summary>
/// Integration tests that require the native <c>ratex_ffi</c> library.
/// These pass only after <c>build-dotnet.sh</c> has built the native library.
/// </summary>
public class RaTeXEngineIntegrationTests
{
    private static bool NativeLibraryAvailable()
    {
        try
        {
            RaTeXEngine.ParseAndLayout("x");
            return true;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
    }

    [Fact]
    public void ParseAndLayout_simple_expression()
    {
        if (!NativeLibraryAvailable()) return;

        var result = RaTeXEngine.ParseAndLayout("x^2 + y^2");

        Assert.NotNull(result);
        Assert.True(result.Width > 0);
        Assert.True(result.Height > 0);
        Assert.NotEmpty(result.Items);
        // All items must be non-null (engine filters unknown variants)
        Assert.All(result.Items, item => Assert.NotNull(item));
    }

    [Fact]
    public void ParseAndLayout_fraction()
    {
        if (!NativeLibraryAvailable()) return;

        var result = RaTeXEngine.ParseAndLayout(@"\frac{-b \pm \sqrt{b^2-4ac}}{2a}");

        Assert.NotEmpty(result.Items);
        Assert.Contains(result.Items, i => i is GlyphPathItem);
        Assert.Contains(result.Items, i => i is LineItem); // fraction bar
    }

    [Fact]
    public void ParseAndLayout_inline_mode_returns_smaller_result()
    {
        if (!NativeLibraryAvailable()) return;

        var display = RaTeXEngine.ParseAndLayout(@"\frac{1}{2}", new RaTeXOptions { DisplayMode = true });
        var inline  = RaTeXEngine.ParseAndLayout(@"\frac{1}{2}", new RaTeXOptions { DisplayMode = false });

        // Display mode fractions are taller than inline
        Assert.True(display.Height >= inline.Height);
    }

    [Fact]
    public void ParseAndLayout_invalid_latex_throws_RaTeXException()
    {
        if (!NativeLibraryAvailable()) return;

        Assert.Throws<RaTeXException>(() => RaTeXEngine.ParseAndLayout(@"\unknowncommand{"));
    }

    [Fact]
    public void ParseAndLayout_null_latex_throws_ArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => RaTeXEngine.ParseAndLayout(null!));
    }

    [Fact]
    public void ParseAndLayout_custom_color_is_applied()
    {
        if (!NativeLibraryAvailable()) return;

        var opts = new RaTeXOptions { Color = new RaTeXColor(1f, 0f, 0f, 1f) };
        var result = RaTeXEngine.ParseAndLayout("x", opts);

        Assert.NotEmpty(result.Items);
        var glyph = result.Items.OfType<GlyphPathItem>().FirstOrDefault();
        Assert.NotNull(glyph);
        Assert.Equal(1f, glyph!.Color.R, precision: 2);
        Assert.Equal(0f, glyph.Color.G, precision: 2);
    }
}
