using System.Text.Json.Serialization;
using RaTeX.Json;

namespace RaTeX;

/// <summary>
/// A single drawing command in a <see cref="DisplayList"/>.
/// Discriminated by the <c>"type"</c> JSON field; unknown variants deserialize as <see langword="null"/>
/// and are filtered out of <see cref="DisplayList.Items"/> per the protocol's forward-compatibility rules.
/// </summary>
[JsonConverter(typeof(DisplayItemConverter))]
public abstract class DisplayItem { }

/// <summary>Render a glyph from a KaTeX font at the given position.</summary>
public sealed class GlyphPathItem : DisplayItem
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Scale { get; init; }
    public string Font { get; init; } = "";
    public uint CharCode { get; init; }
    public RaTeXColor Color { get; init; }
}

/// <summary>Draw a horizontal rule (fraction bar, sqrt bar, etc.).</summary>
public sealed class LineItem : DisplayItem
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Width { get; init; }
    public double Thickness { get; init; }
    public RaTeXColor Color { get; init; }
    public bool? Dashed { get; init; }
}

/// <summary>Fill a rectangle.</summary>
public sealed class RectItem : DisplayItem
{
    public double X { get; init; }
    public double Y { get; init; }
    public double Width { get; init; }
    public double Height { get; init; }
    public RaTeXColor Color { get; init; }
}

/// <summary>Draw or fill a vector path (radical symbols, extensible arrows, etc.).</summary>
public sealed class PathItem : DisplayItem
{
    public double X { get; init; }
    public double Y { get; init; }
    /// <summary>
    /// Path drawing commands. Null elements represent unknown future command variants
    /// (ignored per the DisplayList protocol's forward-compatibility rules).
    /// </summary>
    public PathCommand?[] Commands { get; init; } = [];
    public bool Fill { get; init; }
    public RaTeXColor Color { get; init; }
}
