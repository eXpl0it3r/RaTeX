namespace RaTeX;

/// <summary>
/// A platform-agnostic list of drawing commands produced by <see cref="RaTeXEngine.ParseAndLayout"/>.
/// All geometry values are in <b>em units</b>; multiply by your font size (px/pt) to get screen coordinates.
/// </summary>
/// <remarks>
/// Coordinate system: origin at top-left of the bounding box, X right, Y down.
/// The baseline is at <c>y = Height</c>.
/// </remarks>
public sealed class DisplayList
{
    /// <summary>Protocol version. Treat missing (0) as pre-1.0.</summary>
    public int Version { get; init; }

    /// <summary>Total width in em.</summary>
    public double Width { get; init; }

    /// <summary>Ascent above baseline in em.</summary>
    public double Height { get; init; }

    /// <summary>Descent below baseline in em (positive value).</summary>
    public double Depth { get; init; }

    /// <summary>Ordered drawing commands. Unknown item variants are omitted.</summary>
    public DisplayItem[] Items { get; init; } = [];
}
