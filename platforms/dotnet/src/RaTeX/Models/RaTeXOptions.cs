namespace RaTeX;

/// <summary>
/// Options for <see cref="RaTeXEngine.ParseAndLayout"/>.
/// </summary>
public sealed class RaTeXOptions
{
    /// <summary>Shared default: display mode, black color.</summary>
    public static readonly RaTeXOptions Default = new();

    /// <summary>
    /// <see langword="true"/> (default) for display/block style ($$...$$);
    /// <see langword="false"/> for inline/text style ($...$).
    /// </summary>
    public bool DisplayMode { get; init; } = true;

    /// <summary>
    /// Foreground color. <see langword="null"/> defaults to black in the native engine.
    /// </summary>
    public RaTeXColor? Color { get; init; }
}
